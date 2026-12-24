using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;

namespace WebApi.Tests.Integration;

/// <summary>
/// Keeps the log entries together with the properties of their scopes.
/// </summary>
internal sealed class LogRecorder : ILoggerProvider, ISupportExternalScope
{
    private IExternalScopeProvider _scopeProvider = new LoggerExternalScopeProvider();

    public ConcurrentQueue<RecordedLog> Entries { get; } = new();

    public ILogger CreateLogger(string categoryName) => new Logger(this, categoryName);

    public void SetScopeProvider(IExternalScopeProvider scopeProvider) => _scopeProvider = scopeProvider;

    public void Dispose()
    {
    }

    private sealed class Logger(LogRecorder recorder, string category) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state)
            where TState : notnull =>
            recorder._scopeProvider.Push(state);

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            Dictionary<string, object?> properties = [];
            recorder._scopeProvider.ForEachScope(
                static (scope, target) =>
                {
                    if (scope is not IEnumerable<KeyValuePair<string, object?>> pairs)
                        return;

                    foreach (var (key, value) in pairs)
                        target[key] = value;
                },
                properties);

            recorder.Entries.Enqueue(new RecordedLog(category, exception, properties));
        }
    }
}

/// <summary>
/// Contains a log entry and the scope properties active when it was written.
/// </summary>
internal sealed record RecordedLog(
    string Category,
    Exception? Exception,
    IReadOnlyDictionary<string, object?> ScopeProperties);
