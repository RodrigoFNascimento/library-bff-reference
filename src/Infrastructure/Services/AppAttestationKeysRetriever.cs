using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Services;

/// <summary>
/// Reads the attestation provider keys from a JWKS document.
/// </summary>
/// <remarks>
/// The provider publishes only the keys, without the OpenID Connect discovery document
/// that the default retriever expects.
/// </remarks>
internal sealed class AppAttestationKeysRetriever : IConfigurationRetriever<OpenIdConnectConfiguration>
{
    public async Task<OpenIdConnectConfiguration> GetConfigurationAsync(
        string address,
        IDocumentRetriever retriever,
        CancellationToken cancel)
    {
        var document = await retriever.GetDocumentAsync(address, cancel);
        var configuration = new OpenIdConnectConfiguration();

        foreach (var key in new JsonWebKeySet(document).GetSigningKeys())
            configuration.SigningKeys.Add(key);

        // Failing here prevents an unusable document from replacing the keys in memory.
        return configuration.SigningKeys.Count > 0
            ? configuration
            : throw new InvalidOperationException("The attestation provider did not publish any signing key.");
    }
}
