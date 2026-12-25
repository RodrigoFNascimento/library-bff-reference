using Application.Behaviors;
using Application.Messaging;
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
        services
            .AddTransient<ISender, Sender>()
            .AddRequestHandlers();

        // Order matters: the first registered behavior is the outermost one.
        services
            .AddTransient(typeof(IPipelineBehavior<,>), typeof(EnrichesSpanBehavior<,>))
            .AddTransient(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>))
            .AddTransient(typeof(IPipelineBehavior<,>), typeof(RequiresPinBehavior<,>));

        return services
            .AddScoped<IClientVersionService, ClientVersionService>()
            .AddScoped<ILibraryCardService, LibraryCardService>()
            .AddScoped<IMemberAuthenticator, MemberAuthenticator>()
            .AddScoped<IMemberSessionService, MemberSessionService>();
    }

    private static void AddRequestHandlers(this IServiceCollection services)
    {
        foreach (var type in typeof(DependencyInjection).Assembly.GetTypes())
        {
            if (type.IsAbstract)
                continue;

            foreach (var contract in type.GetInterfaces())
            {
                if (contract.IsGenericType && contract.GetGenericTypeDefinition() == typeof(IRequestHandler<,>))
                    services.AddTransient(contract, type);
            }
        }
    }
}
