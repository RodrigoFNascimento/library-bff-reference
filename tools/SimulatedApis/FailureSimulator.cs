using System.Collections.Concurrent;

namespace SimulatedApis;

/// <summary>
/// Triggers temporary failures to demonstrate the BFF resilience.
/// </summary>
public sealed class FailureSimulator
{
    private readonly ConcurrentDictionary<string, Failure> _failures = new();

    /// <summary>
    /// Schedules failures for paths ending with the suffix.
    /// </summary>
    /// <param name="pathSuffix">End of the affected path, such as <c>/holds</c>.</param>
    /// <param name="statusCode">Returned status.</param>
    /// <param name="count">Number of affected requests.</param>
    public void Schedule(string pathSuffix, int statusCode, int count) =>
        _failures[pathSuffix] = new Failure(statusCode, count);

    /// <summary>
    /// Removes all scheduled failures.
    /// </summary>
    public void Clear() => _failures.Clear();

    /// <summary>
    /// Responds with the scheduled failure, if there is one for the path.
    /// </summary>
    /// <param name="context">Request context.</param>
    /// <param name="next">Rest of the pipeline.</param>
    /// <returns>The pipeline task.</returns>
    public static Task InterceptAsync(HttpContext context, RequestDelegate next)
    {
        var simulator = context.RequestServices.GetRequiredService<FailureSimulator>();
        var statusCode = simulator.Take(context.Request.Path.Value ?? string.Empty);

        if (statusCode is null)
            return next(context);

        context.Response.StatusCode = statusCode.Value;
        return Task.CompletedTask;
    }

    private int? Take(string path)
    {
        foreach (var (suffix, failure) in _failures)
        {
            if (path.EndsWith(suffix, StringComparison.OrdinalIgnoreCase) && failure.TryConsume())
                return failure.StatusCode;
        }

        return null;
    }

    private sealed class Failure(int statusCode, int count)
    {
        private int _remaining = count;

        public int StatusCode { get; } = statusCode;

        public bool TryConsume() => Interlocked.Decrement(ref _remaining) >= 0;
    }
}

/// <summary>
/// Maps the endpoints that control the simulation.
/// </summary>
public static class FailureEndpoints
{
    /// <summary>
    /// Adds the control endpoints.
    /// </summary>
    /// <param name="app">Route builder.</param>
    public static void MapFailureEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/simulation/failures", (FailureRequest request, FailureSimulator simulator) =>
        {
            simulator.Schedule(request.Path, request.Status, request.Count);
            return Results.NoContent();
        });

        app.MapDelete("/simulation/failures", (FailureSimulator simulator) =>
        {
            simulator.Clear();
            return Results.NoContent();
        });

        app.MapDelete("/simulation/tokens", (TokenStore tokens) =>
        {
            tokens.RevokeAll();
            return Results.NoContent();
        });
    }

    /// <summary>
    /// Contains a failure to schedule.
    /// </summary>
    /// <param name="Path">End of the affected path.</param>
    /// <param name="Status">Returned status.</param>
    /// <param name="Count">Number of affected requests.</param>
    public sealed record FailureRequest(string Path, int Status, int Count);
}
