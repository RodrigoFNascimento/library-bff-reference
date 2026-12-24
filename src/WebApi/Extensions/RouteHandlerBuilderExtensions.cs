using WebApi.Filters.EndpointFilters;
using WebApi.OpenApi;

namespace WebApi.Extensions;

/// <summary>
/// Adds policies to individual endpoints.
/// </summary>
internal static class RouteHandlerBuilderExtensions
{
    /// <summary>
    /// Requires proof that the request comes from the genuine app and documents the failures of this check.
    /// </summary>
    /// <param name="builder">Endpoint builder.</param>
    /// <returns>The endpoint builder, for chaining.</returns>
    public static RouteHandlerBuilder RequireAppAttestation(this RouteHandlerBuilder builder) =>
        builder
            .WithMetadata(AppAttestationMetadata.Instance)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .AddEndpointFilter<AppAttestationFilter>();
}
