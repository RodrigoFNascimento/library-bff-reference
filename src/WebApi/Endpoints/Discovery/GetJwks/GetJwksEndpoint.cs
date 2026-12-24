namespace WebApi.Endpoints.Discovery.GetJwks;

/// <summary>
/// Exposes the public keys in the JWKS format.
/// </summary>
internal sealed class GetJwksEndpoint : IEndpointDefinition
{
    public IEndpointRouteBuilder MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/jwks.json", GetJwksHandler.Handle)
            .WithName("GetJwks")
            .WithSummary("Gets the public keys that validate the access tokens.")
            .WithDescription("Returns a JSON Web Key Set, as defined by RFC 7517.")
            .Produces<GetJwksResponse>();

        return app;
    }
}
