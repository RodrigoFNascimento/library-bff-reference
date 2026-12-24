# Integrations

Each downstream API has a port in `Application/Repositories` and a repository in `Infrastructure/Repositories`. The `*ApiResponse` types represent the external contract and never leave that folder.

`DownstreamApiRepository` concentrates what is common: sending, reading the JSON, and converting failures. A missing or null required field is treated as a contract break.

## Registration

```csharp
.AddExternalApi<IFineRepository, FineApiRepository>(configuration, "Fines")
```

This line configures the address, authentication, resilience, and health check. The settings come from `ExternalApis:Defaults`, and the API section can override any value.

## Application authentication

`ApplicationAuthenticationHandler` gets a token from the identity API, through the OAuth 2.0 client credentials flow, and adds it to the requests. The token is cached until 10 seconds before it expires. If the API responds with `401`, a new token is obtained and the request is retried once.

## Resilience

The pipeline, from the outermost to the innermost layer:

| Strategy | Default | Note |
| --- | --- | --- |
| Total timeout | 15 s | Includes all attempts and reading the body |
| Circuit breaker | 50% failures in 60 s, minimum of 10 calls | Opens for 30 s |
| Retry | 2 times, starting at 500 ms | Exponential and with jitter |
| Attempt timeout | 5 s | Includes reading the body |
| New token after `401` | 1 time | |

Only idempotent methods are retried. A `POST` is retried only with the `Idempotency-Key` header, as checkout creation does. The key comes from the app, so it also covers a request that the app repeats ([ADR 5](adr/0005-safe-retries-of-checkouts-and-renewals.md)). Without it, a retry could record two loans. Token issuance is the exception, because it does not change business data.

Session renewal must never receive that header: retrying it would send a refresh token that was already used, and the identity API would revoke the session.

Health checks use a separate circuit breaker and are not retried. If they shared the circuit of the business operations, a failing health route would block an API that still works.

## Cache

| Data | Location | Duration |
| --- | --- | --- |
| Application token | Distributed cache | Token lifetime minus 10 s |
| Branch opening hours | Distributed cache | 10 min |
| Minimum app versions | Memory of the instance | 5 min; the last known ones are kept during an outage |
| Health of each downstream API | Memory of the instance | 5 s |

The minimum app versions are checked on login, session renewal, logout, and loan operations, so an outage of the app management API would block all of them. While it lasts, the BFF uses the last known versions, logs a warning, and tries again every 30 seconds. An instance that has just started knows no version and fails until the API responds.

In development, `Cache:Provider` is `Memory`. With more than one instance, use `Redis`. If Redis becomes unavailable, the operations that depend on the cache fail.

## Triggering failures

The simulated APIs accept scheduled failures, useful for observing resilience:

```http
POST http://localhost:5090/simulation/failures
Content-Type: application/json

{ "path": "/holds", "status": 503, "count": 9 }
```

`path` is the end of the affected route. `DELETE /simulation/failures` removes the failures, and `DELETE /simulation/tokens` revokes the application tokens.
