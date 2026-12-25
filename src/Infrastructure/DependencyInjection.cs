using Application.Providers;
using Application.Repositories;
using Application.Services.AccessTokenIssuer;
using Application.Services.AppAttestation;
using Application.Services.Cryptography;
using Application.Services.PinValidation;
using Application.Services.SigningKeys;
using Application.Services.SpanEnricher;
using Application.Services.SsoTokenIssuer;
using Application.Services.UserAgentParser;
using Infrastructure.ExternalApis;
using Infrastructure.HealthChecks;
using Infrastructure.Providers;
using Infrastructure.Repositories.AppManagement;
using Infrastructure.Repositories.ApplicationAuthentication;
using Infrastructure.Repositories.Branches;
using Infrastructure.Repositories.Circulation;
using Infrastructure.Repositories.DigitalLibrary;
using Infrastructure.Repositories.Fines;
using Infrastructure.Repositories.Identity;
using Infrastructure.Repositories.Members;
using Infrastructure.Repositories.Pins;
using Infrastructure.Services;
using Infrastructure.Settings;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Caching.StackExchangeRedis;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Microsoft.FeatureManagement;
using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;
using Serilog;
using Serilog.Enrichers.Sensitive;
using StackExchange.Redis;

namespace Infrastructure;

/// <summary>
/// Registers the infrastructure layer services.
/// </summary>
public static class DependencyInjection
{
    private const string ReadyHealthCheckTag = "ready";

    /// <summary>
    /// Adds the infrastructure dependencies.
    /// </summary>
    /// <param name="builder">Application builder.</param>
    /// <returns>The configured application builder.</returns>
    public static IHostApplicationBuilder AddInfrastructure(this IHostApplicationBuilder builder)
    {
        var services = builder.Services;
        var configuration = builder.Configuration;

        services
            .AddTime(configuration)
            .AddAuth(configuration)
            .AddAppAttestation(configuration, builder.Environment)
            .AddCache(configuration)
            .AddTelemetry(configuration)
            .AddSso(configuration);

        services.AddFeatureManagement(configuration.GetSection("FeatureManagement"));

        services
            .AddMemoryCache()
            .AddHttpContextAccessor()
            .AddSingleton<IAccessTokenIssuer, AccessTokenIssuer>()
            .AddSingleton<ICryptographyService, CryptographyService>()
            .AddSingleton<IHttpContextProvider, HttpContextProvider>()
            .AddScoped<IPinValidationService, PinValidationService>()
            .AddSingleton<IPublicSigningKeyProvider, PublicSigningKeyProvider>()
            .AddSingleton<ISpanEnricher, SpanEnricher>()
            .AddSingleton<IUserAgentParser, LibraryAppUserAgentParser>();

        services.AddApplicationAuthentication(configuration);

        services
            .AddExternalApi<IAppManagementRepository, AppManagementApiRepository>(configuration, "AppManagement")
            .AddExternalApi<IBranchRepository, BranchApiRepository>(configuration, "Branches")
            .AddExternalApi<ICirculationRepository, CirculationApiRepository>(configuration, "Circulation")
            .AddExternalApi<IDigitalLibraryRepository, DigitalLibraryApiRepository>(configuration, "DigitalLibrary")
            .AddExternalApi<IFineRepository, FineApiRepository>(configuration, "Fines")
            .AddExternalApi<IIdentityRepository, IdentityApiRepository>(configuration, "Identity")
            .AddExternalApi<IMemberRepository, MemberApiRepository>(configuration, "Members")
            .AddExternalApi<IPinRepository, PinApiRepository>(configuration, "Pins");

        return builder;
    }

    private static IServiceCollection AddTime(this IServiceCollection services, IConfiguration configuration)
    {
        services
            .AddOptionsWithValidateOnStart<LibrarySettings>()
            .Bind(configuration.GetRequiredSection(LibrarySettings.SectionName))
            .ValidateDataAnnotations()
            .Validate(
                static settings => settings.HasKnownTimeZone(),
                $"{LibrarySettings.SectionName}:{nameof(LibrarySettings.TimeZone)} is not a known time zone.");

        return services.AddSingleton<TimeProvider, LibraryTimeProvider>();
    }

    private static IServiceCollection AddAuth(this IServiceCollection services, IConfiguration configuration)
    {
        services
            .AddOptionsWithValidateOnStart<JwtSettings>()
            .Bind(configuration.GetRequiredSection(JwtSettings.SectionName))
            .ValidateDataAnnotations();

        services
            .AddKeyedSingleton(JwtSettings.SectionName, static (serviceProvider, _) =>
                new SigningCertificateProvider(
                    serviceProvider.GetRequiredService<IOptions<JwtSettings>>().Value.SigningCertificate,
                    serviceProvider.GetRequiredService<TimeProvider>()))
            .AddSingleton<AccessTokenKeyRing>()
            .AddHealthChecks()
            .AddCheck<AccessTokenCertificateHealthCheck>("Access token certificate", tags: [ReadyHealthCheckTag]);

        // Reading the options at startup reveals an unusable certificate before the first request.
        services
            .AddOptionsWithValidateOnStart<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtSettings>, AccessTokenKeyRing>((options, jwtOptions, keyRing) =>
            {
                var settings = jwtOptions.Value;
                var getCertificatesResult = keyRing.GetCertificates();

                if (getCertificatesResult.IsFailed)
                    throw new InvalidOperationException(
                        "The access tokens cannot be signed and validated. "
                        + getCertificatesResult.Errors[0].Message);

                // Keeps the original claim names, such as "sub".
                options.MapInboundClaims = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidIssuer = settings.Issuer,
                    ValidAudience = settings.Audience,
                    ValidAlgorithms = [SecurityAlgorithms.RsaSha256],
                    ValidTypes = [AccessTokenIssuer.TokenType],
                    IssuerSigningKeys =
                    [
                        .. getCertificatesResult.Value.Select(certificate => new X509SecurityKey(certificate))
                    ],
                    ClockSkew = TimeSpan.FromSeconds(30)
                };
            });

        // An endpoint that does not define its own policy requires a token. Public ones use AllowAnonymous.
        services
            .AddAuthorization(options => options.FallbackPolicy = options.DefaultPolicy)
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer();

        return services;
    }

    private static IServiceCollection AddAppAttestation(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        services
            .AddOptionsWithValidateOnStart<AppAttestationSettings>()
            .Bind(configuration.GetRequiredSection(AppAttestationSettings.SectionName))
            .ValidateDataAnnotations();

        // The key manager below keeps its client, so the connections are renewed instead of the handler.
        services
            .AddHttpClient(AppAttestationSettings.SectionName, client => client.Timeout = TimeSpan.FromSeconds(5))
            .UseSocketsHttpHandler((handler, _) => handler.PooledConnectionLifetime = TimeSpan.FromMinutes(5))
            .SetHandlerLifetime(Timeout.InfiniteTimeSpan);

        // Keeps the provider keys in memory. A token with an unknown key is rejected, but makes the keys be
        // downloaded again in the background, at most once every five minutes.
        services.AddKeyedSingleton<BaseConfigurationManager>(
            AppAttestationSettings.SectionName,
            (serviceProvider, _) => new ConfigurationManager<OpenIdConnectConfiguration>(
                serviceProvider.GetRequiredService<IOptions<AppAttestationSettings>>().Value.JwksUrl,
                new AppAttestationKeysRetriever(),
                new HttpDocumentRetriever(
                    serviceProvider
                        .GetRequiredService<IHttpClientFactory>()
                        .CreateClient(AppAttestationSettings.SectionName))
                {
                    // Whoever changes the keys in transit can forge tokens.
                    RequireHttps = !environment.IsDevelopment()
                }));

        services
            .AddSingleton<IAppAttestationService, AppAttestationService>()
            .AddHealthChecks()
            .AddCheck<AppAttestationHealthCheck>("App attestation", tags: [ReadyHealthCheckTag]);

        return services;
    }

    private static IServiceCollection AddCache(this IServiceCollection services, IConfiguration configuration)
    {
        var section = configuration.GetRequiredSection(CacheSettings.SectionName);

        services
            .AddOptionsWithValidateOnStart<CacheSettings>()
            .Bind(section)
            .ValidateDataAnnotations();

        services.AddHealthChecks()
            .AddCheck<CacheHealthCheck>("Cache", tags: [ReadyHealthCheckTag]);

        if (section.GetValue<CacheProvider>(nameof(CacheSettings.Provider)) == CacheProvider.Memory)
            return services.AddDistributedMemoryCache();

        services.AddSingleton<IConnectionMultiplexer>(serviceProvider =>
        {
            var settings = serviceProvider.GetRequiredService<IOptions<CacheSettings>>().Value;

            return ConnectionMultiplexer.Connect(settings.ConnectionString);
        });

        services.AddStackExchangeRedisCache(_ => { });

        services
            .AddOptions<RedisCacheOptions>()
            .Configure<IServiceProvider>((options, serviceProvider) =>
            {
                options.ConnectionMultiplexerFactory = () =>
                    Task.FromResult(serviceProvider.GetRequiredService<IConnectionMultiplexer>());
                options.InstanceName = CacheSettings.InstanceName;
            });

        services.ConfigureOpenTelemetryTracerProvider(tracing => tracing.AddRedisInstrumentation());

        return services;
    }

    private static IServiceCollection AddTelemetry(this IServiceCollection services, IConfiguration configuration)
    {
        // Without a configured collector, nothing is exported.
        var exportsTelemetry = !string.IsNullOrWhiteSpace(configuration["OTEL_EXPORTER_OTLP_ENDPOINT"]);

        services.AddSerilog(logger =>
        {
            logger
                .ReadFrom.Configuration(configuration)
                .Enrich.FromLogContext()
                .Enrich.WithSensitiveDataMasking(options =>
                {
                    options.MaskingOperators = [];

                    foreach (var property in configuration.GetSection("SensitiveLogProperties").Get<string[]>() ?? [])
                        options.MaskProperties.Add(MaskProperty.WithDefaults(property));
                });

            // The sink reads the address, protocol, and headers from the OTEL_* environment variables.
            if (exportsTelemetry)
                logger.WriteTo.OpenTelemetry();
        });

        var telemetryBuilder = services.AddOpenTelemetry()
            .WithTracing(tracing => tracing
                .AddAspNetCoreInstrumentation(options => options.RecordException = true)
                .AddHttpClientInstrumentation())
            .WithMetrics(metrics => metrics
                .AddAspNetCoreInstrumentation()
                .AddHttpClientInstrumentation()
                .AddRuntimeInstrumentation());

        if (exportsTelemetry)
            telemetryBuilder.UseOtlpExporter();

        return services;
    }

    private static IServiceCollection AddSso(this IServiceCollection services, IConfiguration configuration)
    {
        services
            .AddOptionsWithValidateOnStart<EbookPartnerSettings>()
            .Bind(configuration.GetRequiredSection(EbookPartnerSettings.SectionName))
            .ValidateDataAnnotations();

        services
            .AddKeyedSingleton(EbookPartnerSettings.SectionName, static (serviceProvider, _) =>
                new SigningCertificateProvider(
                    serviceProvider.GetRequiredService<IOptions<EbookPartnerSettings>>().Value.SigningCertificate,
                    serviceProvider.GetRequiredService<TimeProvider>()))
            .AddSingleton<ISsoTokenIssuer, SsoTokenIssuer>()
            .AddHealthChecks()
            .AddCheck<SsoTokenIssuerHealthCheck>("SSO token issuer", tags: [ReadyHealthCheckTag]);

        return services;
    }

    private static IServiceCollection AddApplicationAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddOptionsWithValidateOnStart<ApplicationCredentials>()
            .Bind(configuration.GetRequiredSection(ApplicationCredentials.SectionName))
            .ValidateDataAnnotations();

        // Uses the identity API settings, but without the authentication handler,
        // which would depend on this same client to get the token.
        services
            .AddHttpClient<IApplicationAuthenticationRepository, ApplicationAuthenticationRepository>()
            .ConfigureExternalApi("Identity")
            .AddTokenEndpointResilience("Identity");

        return services;
    }

    private static IServiceCollection AddExternalApi<TRepository, TImplementation>(
        this IServiceCollection services,
        IConfiguration configuration,
        string name)
        where TRepository : class, IHealthCheckable
        where TImplementation : class, TRepository
    {
        services
            .AddOptionsWithValidateOnStart<ExternalApiSettings>(name)
            .Bind(configuration.GetRequiredSection($"{ExternalApiSettings.SectionName}:Defaults"))
            .Bind(configuration.GetRequiredSection($"{ExternalApiSettings.SectionName}:{name}"))
            .ValidateDataAnnotations();

        services
            .AddHttpClient<TRepository, TImplementation>()
            .ConfigureExternalApi(name)
            .AddApplicationAuthentication()
            .AddDownstreamResilience(name);

        services.AddHealthChecks()
            .AddCheck<ExternalApiHealthCheck<TRepository>>(name, tags: [ReadyHealthCheckTag]);

        return services;
    }
}
