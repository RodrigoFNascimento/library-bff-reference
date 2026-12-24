using Application.Behaviors;
using Application.Services.ClientVersion;
using Application.Services.LibraryCards;
using Application.Services.MemberAuthenticator;
using Application.Services.MemberSession;
using Microsoft.Extensions.DependencyInjection;

namespace Application;

/// <summary>
/// Registers the application layer services.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Adds the application dependencies.
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection"/> instance to configure.</param>
    /// <returns>The configured <see cref="IServiceCollection"/> instance.</returns>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(config =>
        {
            config.RegisterServicesFromAssemblyContaining(typeof(DependencyInjection));

            // Order matters: the first registered behavior is the outermost one.
            config.AddOpenBehavior(typeof(EnrichesSpanBehavior<,>));
            config.AddOpenBehavior(typeof(LoggingBehavior<,>));
            config.AddOpenBehavior(typeof(RequiresPinBehavior<,>));
        });

        return services
            .AddSingleton(TimeProvider.System)
            .AddScoped<IClientVersionService, ClientVersionService>()
            .AddScoped<ILibraryCardService, LibraryCardService>()
            .AddScoped<IMemberAuthenticator, MemberAuthenticator>()
            .AddScoped<IMemberSessionService, MemberSessionService>();
    }
}
