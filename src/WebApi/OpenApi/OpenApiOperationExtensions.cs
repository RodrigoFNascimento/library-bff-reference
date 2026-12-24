using Microsoft.OpenApi;

namespace WebApi.OpenApi;

/// <summary>
/// Extends OpenAPI operations.
/// </summary>
internal static class OpenApiOperationExtensions
{
    /// <summary>
    /// Adds a required header to the operation.
    /// </summary>
    /// <param name="operation">Documented operation.</param>
    /// <param name="name">Header name.</param>
    /// <param name="description">Header description.</param>
    public static void AddRequiredHeader(this OpenApiOperation operation, string name, string description)
    {
        operation.Parameters ??= [];
        operation.Parameters.Add(new OpenApiParameter
        {
            Name = name,
            In = ParameterLocation.Header,
            Required = true,
            Description = description,
            Schema = new OpenApiSchema { Type = JsonSchemaType.String }
        });
    }
}
