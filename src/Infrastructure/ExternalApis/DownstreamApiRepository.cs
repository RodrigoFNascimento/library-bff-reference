using Application.Constants;
using Application.Reasons;
using Application.Repositories;
using FluentResults;
using Polly.CircuitBreaker;
using Polly.Timeout;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Infrastructure.ExternalApis;

/// <summary>
/// Converts responses and failures of a downstream API into <see cref="Result"/>.
/// </summary>
/// <remarks>
/// Details received from the API are kept in the error cause, used in logs. The main message
/// is always safe for the member.
/// </remarks>
internal abstract class DownstreamApiRepository : IHealthCheckable
{
    // A missing or null required field is treated as a contract break.
    private static readonly JsonSerializerOptions _serializerOptions = new(JsonSerializerDefaults.Web)
    {
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true
    };

    private readonly HttpClient _httpClient;
    private readonly string _resourceName;

    /// <summary>
    /// Initializes the repository.
    /// </summary>
    /// <param name="httpClient">HTTP client configured for the API.</param>
    /// <param name="resourceName">API name used in error messages.</param>
    protected DownstreamApiRepository(HttpClient httpClient, string resourceName)
    {
        _httpClient = httpClient;
        _resourceName = resourceName;
    }

    public async Task<Result> CheckHealthAsync(CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, HttpRequestMessageExtensions.HealthPath);
        request.MarkAsHealthCheck();

        return await SendAsync(request, cancellationToken);
    }

    /// <summary>
    /// Encodes a value for safe use as a path segment.
    /// </summary>
    /// <param name="value">Original value.</param>
    /// <returns>The encoded value.</returns>
    protected static string Segment(string value) => Uri.EscapeDataString(value);

    /// <summary>
    /// Sends a request whose response content is not used.
    /// </summary>
    /// <param name="request">Request.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <param name="mapError">Converts operation-specific statuses; <see langword="null"/> uses the default.</param>
    /// <returns>Success for 2xx statuses; otherwise, a failure.</returns>
    protected async Task<Result> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken,
        Func<HttpStatusCode, Error?>? mapError = null)
    {
        var sendResult = await SendAsync(
            request,
            static (_, _) => Task.FromResult(true),
            mapError,
            cancellationToken);

        return sendResult.ToResult();
    }

    /// <summary>
    /// Queries a resource and deserializes the response.
    /// </summary>
    /// <typeparam name="TContent">Expected content type.</typeparam>
    /// <param name="requestUri">Relative address.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The received content, or a failure.</returns>
    protected async Task<Result<TContent>> GetAsync<TContent>(
        string requestUri,
        CancellationToken cancellationToken)
        where TContent : class
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, requestUri);

        return await SendAsync<TContent>(request, cancellationToken);
    }

    /// <summary>
    /// Sends a request and deserializes the response.
    /// </summary>
    /// <typeparam name="TContent">Expected content type.</typeparam>
    /// <param name="request">Request.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <param name="mapError">Converts operation-specific statuses; <see langword="null"/> uses the default.</param>
    /// <returns>The received content, or a failure.</returns>
    protected Task<Result<TContent>> SendAsync<TContent>(
        HttpRequestMessage request,
        CancellationToken cancellationToken,
        Func<HttpStatusCode, Error?>? mapError = null)
        where TContent : class =>
        SendAsync(
            request,
            static async (content, token) =>
                await content.ReadFromJsonAsync<TContent>(_serializerOptions, token)
                ?? throw new JsonException("The response body is null."),
            mapError,
            cancellationToken);

    private async Task<Result<TContent>> SendAsync<TContent>(
        HttpRequestMessage request,
        Func<HttpContent, CancellationToken, Task<TContent>> readContentAsync,
        Func<HttpStatusCode, Error?>? mapError,
        CancellationToken cancellationToken)
    {
        try
        {
            using var response = await _httpClient.SendAsync(request, cancellationToken);

            if (response.IsSuccessStatusCode)
                return Result.Ok(await readContentAsync(response.Content, cancellationToken));

            var error = mapError?.Invoke(response.StatusCode) ?? CreateDefaultError(response.StatusCode);
            var detail = await ReadProblemDetailAsync(response.Content, cancellationToken);

            return error
                .CausedBy(detail ?? $"{_resourceName} responded with status {(int)response.StatusCode}.")
                .WithMetadata(MetadataKeys.ResponseStatusCode, (int)response.StatusCode);
        }
        catch (Exception exception) when (exception
            is HttpRequestException
            or TimeoutRejectedException
            or BrokenCircuitException)
        {
            return new Error($"Connection failure: {_resourceName}.")
                .CausedBy(exception);
        }
        catch (JsonException exception)
        {
            return new Error($"Response in an unexpected format: {_resourceName}.")
                .CausedBy(exception);
        }
    }

    private Error CreateDefaultError(HttpStatusCode statusCode) => statusCode switch
    {
        HttpStatusCode.NotFound => new ContentNotFoundError(),
        HttpStatusCode.Conflict or HttpStatusCode.UnprocessableEntity => new BusinessError(),
        _ => new Error($"Integration failure: {_resourceName}.")
    };

    private static async Task<string?> ReadProblemDetailAsync(
        HttpContent content,
        CancellationToken cancellationToken)
    {
        if (content.Headers.ContentType?.MediaType?.EndsWith("json", StringComparison.OrdinalIgnoreCase) != true)
            return null;

        try
        {
            var problem = await content.ReadFromJsonAsync<ProblemResponse>(cancellationToken);

            return problem?.Detail ?? problem?.Title;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private sealed record ProblemResponse(string? Title, string? Detail);
}
