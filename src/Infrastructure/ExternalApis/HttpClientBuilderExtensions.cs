using Application.Repositories;
using Infrastructure.Settings;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Polly;
using Polly.Timeout;
using System.Net;

namespace Infrastructure.ExternalApis;

/// <summary>
/// Configures the HTTP clients of the downstream APIs.
/// </summary>
internal static class HttpClientBuilderExtensions
{
    /// <summary>
    /// Sets the API address and delegates timeouts to the resilience pipeline.
    /// </summary>
    /// <param name="builder">HTTP client builder.</param>
    /// <param name="name">API name in <see cref="ExternalApiSettings"/>.</param>
    /// <returns>The HTTP client builder.</returns>
    public static IHttpClientBuilder ConfigureExternalApi(this IHttpClientBuilder builder, string name) =>
        builder.ConfigureHttpClient((serviceProvider, httpClient) =>
        {
            var settings = serviceProvider
                .GetRequiredService<IOptionsMonitor<ExternalApiSettings>>()
                .Get(name);

            httpClient.BaseAddress = new Uri(settings.Url);
            httpClient.Timeout = Timeout.InfiniteTimeSpan;
        });

    /// <summary>
    /// Adds the application token to requests.
    /// </summary>
    /// <param name="builder">HTTP client builder.</param>
    /// <returns>The HTTP client builder.</returns>
    public static IHttpClientBuilder AddApplicationAuthentication(this IHttpClientBuilder builder) =>
        builder.AddHttpMessageHandler(serviceProvider => new ApplicationAuthenticationHandler(
            serviceProvider.GetRequiredService<IApplicationAuthenticationRepository>(),
            serviceProvider.GetRequiredService<ILogger<ApplicationAuthenticationHandler>>()));

    /// <summary>
    /// Adds downstream API resilience, including token renewal after <c>401</c>.
    /// </summary>
    /// <remarks>
    /// From the outermost to the innermost layer: total timeout, circuit breaker, retry of transient
    /// failures, attempt timeout, and retry with a new token. The timeouts include reading the body.
    /// Health checks use a separate instance of the pipeline, so their failures do not open the circuit
    /// of the business operations.
    /// </remarks>
    /// <param name="builder">HTTP client builder.</param>
    /// <param name="name">API name in <see cref="ExternalApiSettings"/>.</param>
    /// <returns>The HTTP client builder.</returns>
    public static IHttpClientBuilder AddDownstreamResilience(this IHttpClientBuilder builder, string name)
    {
        var pipelineBuilder = builder.AddResilienceHandler($"{name}-pipeline", (pipeline, context) =>
        {
            context.EnableReloads<ExternalApiSettings>(name);
            var settings = context.GetOptions<ExternalApiSettings>(name);
            var resilience = settings.Resilience;

            resilience.CircuitBreaker.ShouldHandle = args =>
                ValueTask.FromResult(IsTransientFailure(args.Outcome));

            resilience.Retry.ShouldHandle = args =>
                ValueTask.FromResult(
                    args.Context.GetRequestMessage() is { } request
                    && request.IsRetrySafe()
                    && !request.IsHealthCheck()
                    && IsTransientFailure(args.Outcome));

            pipeline
                .AddTimeout(resilience.TotalRequestTimeout)
                .AddCircuitBreaker(resilience.CircuitBreaker)
                .AddRetry(resilience.Retry)
                .AddTimeout(resilience.AttemptTimeout)
                .AddRetry(CreateAuthenticationRetry(context.ServiceProvider));
        });

        pipelineBuilder.SelectPipelineBy(static _ => static request =>
            request.IsHealthCheck() ? "health-check" : "business");

        return builder.AddResponseBuffering();
    }

    /// <summary>
    /// Adds resilience to the endpoint that issues the application tokens.
    /// </summary>
    /// <remarks>
    /// Issuing a token does not change business data, so the <c>POST</c> can be retried.
    /// </remarks>
    /// <param name="builder">HTTP client builder.</param>
    /// <param name="name">API name in <see cref="ExternalApiSettings"/>.</param>
    /// <returns>The HTTP client builder.</returns>
    public static IHttpClientBuilder AddTokenEndpointResilience(this IHttpClientBuilder builder, string name)
    {
        builder.AddResilienceHandler($"{name}-token-pipeline", (pipeline, context) =>
        {
            context.EnableReloads<ExternalApiSettings>(name);
            var resilience = context.GetOptions<ExternalApiSettings>(name).Resilience;

            var retry = new HttpRetryStrategyOptions
            {
                BackoffType = resilience.Retry.BackoffType,
                Delay = resilience.Retry.Delay,
                MaxRetryAttempts = resilience.Retry.MaxRetryAttempts,
                UseJitter = resilience.Retry.UseJitter,
                ShouldHandle = args => ValueTask.FromResult(IsTransientFailure(args.Outcome))
            };

            pipeline
                .AddTimeout(resilience.TotalRequestTimeout)
                .AddRetry(retry)
                .AddTimeout(resilience.AttemptTimeout);
        });

        return builder.AddResponseBuffering();
    }

    // Must be added after the resilience handler, to run inside its timeouts.
    private static IHttpClientBuilder AddResponseBuffering(this IHttpClientBuilder builder) =>
        builder.AddHttpMessageHandler(static () => new ResponseBufferingHandler());

    private static HttpRetryStrategyOptions CreateAuthenticationRetry(IServiceProvider serviceProvider) =>
        new()
        {
            MaxRetryAttempts = 1,
            Delay = TimeSpan.Zero,
            ShouldHandle = args => ValueTask.FromResult(
                args.Outcome.Result?.StatusCode == HttpStatusCode.Unauthorized
                && args.Context.GetRequestMessage()?.IsHealthCheck() == false),
            OnRetry = async args =>
            {
                // The cached token may have been revoked before expiring.
                var authenticateResult = await ApplicationAuthenticationHandler.AuthenticateAsync(
                    args.Context.GetRequestMessage()!,
                    serviceProvider.GetRequiredService<IApplicationAuthenticationRepository>(),
                    bypassCache: true,
                    args.Context.CancellationToken);

                if (authenticateResult.IsFailed)
                    serviceProvider
                        .GetRequiredService<ILogger<ApplicationAuthenticationHandler>>()
                        .LogError(
                            "Failed to renew the application token: {ErrorMessage}",
                            authenticateResult.Errors[0].Message);
            }
        };

    private static bool IsTransientFailure(Outcome<HttpResponseMessage> outcome) =>
        outcome.Exception is HttpRequestException or TimeoutRejectedException
        || outcome.Result?.StatusCode
            is HttpStatusCode.RequestTimeout
            or HttpStatusCode.TooManyRequests
            or HttpStatusCode.InternalServerError
            or HttpStatusCode.BadGateway
            or HttpStatusCode.ServiceUnavailable
            or HttpStatusCode.GatewayTimeout;
}
