# Error handling

Operations that can fail return `Result` or `Result<T>`, from FluentResults. The error type defines the HTTP response, configured in `WebApi/DependencyInjection.cs`:

| Error | Status | Use |
| --- | :---: | --- |
| `ValidationError` | 400 | Invalid data or headers |
| `SecurityError` | 401, 403, 422, or 429 | Credentials, app attestation, PIN, or blocking |
| `ContentNotFoundError` | 404 | Resource that does not exist or belongs to another member |
| `BusinessError` | 422 | Business rule not met |
| `ClientUpgradeRequiredError` | 426 | Outdated app |
| Others | 500 | Integration failure or defect |

The responses follow RFC 9457 (*problem details*) and include `traceId`, which makes it possible to locate the request in the logs.

## What the client sees

The message of a known error is written for the member. Details from a downstream API stay in the error cause, used only in logs. Unknown errors always produce the same generic response.

Unhandled exceptions reach `GlobalExceptionHandler`, which logs the details and returns that same response.

## Be careful with `Value`

Reading `Value` on a failed result throws an exception. Check `IsFailed` first or use `ValueOrDefault`.
