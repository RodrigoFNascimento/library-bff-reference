using Application.Reasons;
using Application.Reasons.Security;
using Asp.Versioning;
using FluentResults.HttpMapping;
using FluentResults.HttpMapping.Extensions;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using System.Net;
using WebApi.Handlers;
using WebApi.OpenApi;

namespace WebApi;

/// <summary>
/// Registers the presentation layer services.
/// </summary>
internal static class DependencyInjection
{
    /// <summary>
    /// Adds the presentation layer dependencies.
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection"/> instance to configure.</param>
    /// <returns>The configured <see cref="IServiceCollection"/> instance.</returns>
    public static IServiceCollection AddWebApi(this IServiceCollection services)
    {
        services
            .AddHealthChecks()
            .AddCheck("self", () => HealthCheckResult.Healthy(), ["live"]);

        // Trusted proxies must be configured per environment. Otherwise, only
        // headers sent from the host itself are accepted.
        services.Configure<ForwardedHeadersOptions>(options =>
            options.ForwardedHeaders = ForwardedHeaders.XForwardedProto | ForwardedHeaders.XForwardedFor);

        return services
            .AddDocumentation()
            .AddExceptionHandler<GlobalExceptionHandler>()
            .AddProblemDetails(options => options.CustomizeProblemDetails = context =>
            {
                if (context.ProblemDetails is HttpValidationProblemDetails)
                    context.ProblemDetails.Title = "The request data is invalid.";
            })
            .AddResultMapping()
            .AddValidation();
    }

    private static IServiceCollection AddDocumentation(this IServiceCollection services)
    {
        services
            .ConfigureAll<OpenApiOptions>(options => options
                .AddOperationTransformer<BearerSecurityOperationTransformer>()
                .AddOperationTransformer<AppAttestationOperationTransformer>()
                .AddOperationTransformer<ClientVersionValidationOperationTransformer>()
                .AddDocumentTransformer<BearerSecuritySchemeTransformer>())
            .AddApiVersioning(options =>
            {
                options.ReportApiVersions = true;
                options.ApiVersionReader = new UrlSegmentApiVersionReader();
            })
            .AddApiExplorer(options =>
            {
                options.GroupNameFormat = "'v'VVV";
                options.SubstituteApiVersionInUrl = true;
            })
            .AddOpenApi();

        return services;
    }

    private static IServiceCollection AddResultMapping(this IServiceCollection services) =>
        services.AddHttpResultMapping(mapper =>
        {
            mapper
                .WhenReason<ValidationError>()
                .Problem(p => p.WithValidationProblem<ValidationError>(e => e.Errors));

            mapper
                .WhenReason<SecurityError>(error => error.FailureCode == SecurityFailures.InvalidCredentials)
                .WithHeader("WWW-Authenticate", "Bearer realm=\"api\"")
                .Problem(p => p
                    .WithStatus(HttpStatusCode.Unauthorized)
                    .WithTitle("Invalid credentials.")
                    .WithDetail(context => context.Result.FirstReason<SecurityError>().Message)
                    .WithExtension("code", _ => SecurityFailures.InvalidCredentials.Value));

            mapper
                .WhenReason<SecurityError>(error => error.FailureCode == SecurityFailures.InvalidRefreshToken)
                .WithHeader("WWW-Authenticate", "Bearer realm=\"api\"")
                .Problem(p => p
                    .WithStatus(HttpStatusCode.Unauthorized)
                    .WithTitle("Session ended.")
                    .WithDetail(context => context.Result.FirstReason<SecurityError>().Message)
                    .WithExtension("code", _ => SecurityFailures.InvalidRefreshToken.Value));

            mapper
                .WhenReason<SecurityError>(error => error.FailureCode == SecurityFailures.InvalidAppAttestation)
                .Problem(p => p
                    .WithStatus(HttpStatusCode.Forbidden)
                    .WithTitle("App not recognized.")
                    .WithDetail(context => context.Result.FirstReason<SecurityError>().Message)
                    .WithExtension("code", _ => SecurityFailures.InvalidAppAttestation.Value));

            mapper
                .WhenReason<SecurityError>(error => error.FailureCode == SecurityFailures.InvalidPin)
                .Problem(p => p
                    .WithStatus(HttpStatusCode.UnprocessableEntity)
                    .WithTitle("The request cannot be processed.")
                    .WithDetail(context => context.Result.FirstReason<SecurityError>().Message)
                    .WithExtension("code", _ => SecurityFailures.InvalidPin.Value));

            mapper
                .WhenReason<SecurityError>(error =>
                    error.FailureCode == SecurityFailures.AuthenticationTemporarilyBlocked)
                .Problem(p => p
                    .WithStatus(HttpStatusCode.TooManyRequests)
                    .WithTitle("Authentication temporarily blocked.")
                    .WithDetail(context => context.Result.FirstReason<SecurityError>().Message)
                    .WithExtension("code", _ => SecurityFailures.AuthenticationTemporarilyBlocked.Value));

            mapper
                .WhenReason<ClientUpgradeRequiredError>()
                .WithHeader(
                    "Minimum-Version",
                    context => context.Result.FirstReason<ClientUpgradeRequiredError>().MinimumVersion.ToString())
                .Problem(p => p
                    .WithStatus(HttpStatusCode.UpgradeRequired)
                    .WithTitle("Update required.")
                    .WithDetail(context => context.Result.FirstReason<ClientUpgradeRequiredError>().Message));

            mapper
                .WhenReason<ContentNotFoundError>()
                .Problem(p => p
                    .WithStatus(HttpStatusCode.NotFound)
                    .WithTitle("Resource not found.")
                    .WithDetail(context => context.Result.FirstReason<ContentNotFoundError>().Message));

            mapper
                .WhenReason<BusinessError>()
                .Problem(p => p
                    .WithStatus(HttpStatusCode.UnprocessableEntity)
                    .WithTitle("The request does not meet the business rules.")
                    .WithDetail(context => context.Result.FirstReason<BusinessError>().Message)
                    .WithExtension("code", _ => "business.rule_violation"));

            // Must be the last rule: the internal error message is never exposed.
            mapper
                .WhenFailure()
                .Problem(p => p
                    .WithStatus(HttpStatusCode.InternalServerError)
                    .WithTitle(GlobalExceptionHandler.Title)
                    .WithDetail(GlobalExceptionHandler.Detail));
        });
}
