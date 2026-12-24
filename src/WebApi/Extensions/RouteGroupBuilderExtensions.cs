using WebApi.Filters.EndpointFilters;
using WebApi.OpenApi;

namespace WebApi.Extensions;

/// <summary>
/// Adds common policies to endpoint groups.
/// </summary>
internal static class RouteGroupBuilderExtensions
{
    /// <summary>
    /// Requires a minimum version of the client app.
    /// </summary>
    /// <param name="builder">Group builder.</param>
    /// <returns>The group builder, for chaining.</returns>
    public static RouteGroupBuilder RequireClientVersionValidation(this RouteGroupBuilder builder) =>
        builder
            .WithMetadata(ClientVersionValidationMetadata.Instance)
            .ProducesProblem(StatusCodes.Status426UpgradeRequired)
            .AddEndpointFilter<ClientVersionValidationFilter>();
}
