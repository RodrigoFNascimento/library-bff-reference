using Application.Constants;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace WebApi.OpenApi;

/// <summary>
/// Documents the headers required by app version validation.
/// </summary>
internal sealed class ClientVersionValidationOperationTransformer : IOpenApiOperationTransformer
{
    public Task TransformAsync(
        OpenApiOperation operation,
        OpenApiOperationTransformerContext context,
        CancellationToken cancellationToken)
    {
        if (context.Description.ActionDescriptor.EndpointMetadata.OfType<ClientVersionValidationMetadata>().Any())
        {
            operation.AddRequiredHeader(HttpHeaderNames.ClientPlatform, "App platform: iOS or Android.");
            operation.AddRequiredHeader(HttpHeaderNames.ClientVersion, "Semantic version of the app.");
        }

        return Task.CompletedTask;
    }
}
