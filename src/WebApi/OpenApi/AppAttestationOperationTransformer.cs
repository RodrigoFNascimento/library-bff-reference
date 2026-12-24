using Application.Constants;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace WebApi.OpenApi;

/// <summary>
/// Documents the header required by the app attestation.
/// </summary>
internal sealed class AppAttestationOperationTransformer : IOpenApiOperationTransformer
{
    public Task TransformAsync(
        OpenApiOperation operation,
        OpenApiOperationTransformerContext context,
        CancellationToken cancellationToken)
    {
        if (context.Description.ActionDescriptor.EndpointMetadata.OfType<AppAttestationMetadata>().Any())
            operation.AddRequiredHeader(
                HttpHeaderNames.ClientAttestation,
                "Token of the attestation provider, which proves that the app is genuine.");

        return Task.CompletedTask;
    }
}
