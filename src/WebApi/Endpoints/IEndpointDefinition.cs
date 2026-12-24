namespace WebApi.Endpoints;

/// <summary>
/// Defines an application endpoint.
/// </summary>
internal interface IEndpointDefinition
{
    /// <summary>
    /// Maps the endpoint.
    /// </summary>
    /// <param name="app">Group route builder.</param>
    /// <returns>The route builder, for chaining.</returns>
    IEndpointRouteBuilder MapEndpoint(IEndpointRouteBuilder app);
}
