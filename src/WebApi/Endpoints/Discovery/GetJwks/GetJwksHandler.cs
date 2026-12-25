using Application.Messaging;
using Application.UseCases.Discovery.GetSigningKeys;
using FluentResults.HttpMapping.Execution;

namespace WebApi.Endpoints.Discovery.GetJwks;

/// <summary>
/// Adapts the public key query to the HTTP contract.
/// </summary>
internal static class GetJwksHandler
{
    /// <summary>
    /// Gets the public keys and converts the result to HTTP.
    /// </summary>
    /// <param name="sender">Use case mediator.</param>
    /// <param name="httpResultMapper">HTTP result mapper.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The HTTP result.</returns>
    public static async Task<IResult> Handle(
        ISender sender,
        IHttpResultMapper httpResultMapper,
        CancellationToken cancellationToken)
    {
        var getSigningKeysResult = await sender.Send(new GetSigningKeysRequest(), cancellationToken);

        return httpResultMapper.Map(getSigningKeysResult.Map(response => new GetJwksResponse(
            [.. response.Keys.Select(key => new JsonWebKeyResponse(
                KeyType: "RSA",
                Use: "sig",
                key.KeyId,
                key.Algorithm,
                key.Modulus,
                key.Exponent))])));
    }
}
