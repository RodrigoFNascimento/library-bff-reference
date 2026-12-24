# Observability

## Logs

Serilog writes JSON to the console. Each entry includes the trace, the app version, the member, and the session, when known.

`LoggingBehavior` logs the request that failed. The properties listed in `SensitiveLogProperties` are replaced with `***MASKED***`, including inside objects. When creating a sensitive field, include the C# property name in that list.

Masking works by property name. It does not find a secret written in the text of a message.

When a collector is configured, the same entries are also exported through the OpenTelemetry Protocol (OTLP), after masking.

## Traces and metrics

OpenTelemetry instruments ASP.NET Core, `HttpClient`, the runtime, and Redis. Logs, traces, and metrics are exported only when `OTEL_EXPORTER_OTLP_ENDPOINT` is set.

When running with [Aspire](../README.md#run-with-aspire), this variable is set automatically and the data appears in the dashboard. The simulated APIs do not export telemetry.

A span is marked as an error only on unexpected failures. An invalid PIN, for example, must not trigger alerts.

## Health

| Route | Checks | Use |
| --- | --- | --- |
| `/alive` | The process responds | Restart the instance |
| `/health` | Cache, certificates, app attestation keys, and downstream APIs | Take the instance out of load balancing |

An unavailable downstream API or attestation provider results in `Degraded`, which still responds with `200`: the other screens keep working. Only the cache makes the application `Unhealthy`.

The result of each downstream API is reused for 5 seconds, so a change in its availability may take that long to appear in `/health`.
