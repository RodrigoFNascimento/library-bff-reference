namespace Infrastructure.ExternalApis;

/// <summary>
/// Classifies the requests sent to downstream APIs.
/// </summary>
internal static class HttpRequestMessageExtensions
{
    /// <summary>
    /// Name of the header that makes it safe to retry a non-idempotent operation.
    /// </summary>
    public const string IdempotencyKeyHeader = "Idempotency-Key";

    /// <summary>
    /// Relative path of the downstream API health check.
    /// </summary>
    public const string HealthPath = "health";

    private static readonly HttpRequestOptionsKey<bool> _healthCheckKey = new("HealthCheck");

    /// <summary>
    /// Marks the request as a health check, which is sent without authentication or retries.
    /// </summary>
    /// <param name="request">Request to mark.</param>
    /// <remarks>
    /// The mark is explicit because the URL of a business operation may also end with the health path.
    /// </remarks>
    public static void MarkAsHealthCheck(this HttpRequestMessage request) =>
        request.Options.Set(_healthCheckKey, true);

    /// <summary>
    /// Checks whether the request was marked as a health check.
    /// </summary>
    /// <param name="request">Request to evaluate.</param>
    /// <returns><see langword="true"/> for health checks; otherwise, <see langword="false"/>.</returns>
    public static bool IsHealthCheck(this HttpRequestMessage request) =>
        request.Options.TryGetValue(_healthCheckKey, out var isHealthCheck) && isHealthCheck;

    /// <summary>
    /// Checks whether the request can be retried without duplicating effects.
    /// </summary>
    /// <param name="request">Request to evaluate.</param>
    /// <returns>
    /// <see langword="true"/> for idempotent methods or requests with <c>Idempotency-Key</c>;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public static bool IsRetrySafe(this HttpRequestMessage request) =>
        request.Headers.Contains(IdempotencyKeyHeader)
        || request.Method == HttpMethod.Get
        || request.Method == HttpMethod.Head
        || request.Method == HttpMethod.Put
        || request.Method == HttpMethod.Delete
        || request.Method == HttpMethod.Options;
}
