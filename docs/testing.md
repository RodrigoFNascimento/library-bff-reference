# Testing

```powershell
dotnet test
```

| Project | What it checks |
| --- | --- |
| `Domain.Tests.Unit` | Rules and their limits |
| `Application.Tests.Unit` | Use cases and behaviors, with substituted ports |
| `Infrastructure.Tests.Unit` | Mappings, resilience, cache, and tokens, with simulated HTTP responses |
| `WebApi.Tests.Unit` | Result conversion, filters, and exceptions |
| `WebApi.Tests.Integration` | Complete flows, from the HTTP contract to the simulated APIs |
| `Architecture.Tests` | Dependencies between projects |

The integration tests start the BFF in memory and the simulated APIs on a free port. They do not need Docker and use the in-memory cache; therefore, they do not cover Redis.

To test an endpoint with a feature flag disabled, use `CreateMemberClientAsync` from `LibraryBffFixture` with `disabledFeature`. It starts a separate instance of the BFF and logs in to it. Each instance generates its own signing key, so a token from the shared instance receives `401`.

### Checking logs

When all the integration tests run together, the console may not show every log entry of the BFF. A missing entry does not prove that nothing was logged. To investigate, run the test alone:

```powershell
dotnet test --project tests/WebApi.Tests.Integration --filter-method "*Login_WhenAppIsOutdated_ShouldReturn426"
```

To check a log entry in a test, use `LogRecorder`, as in `UnhandledExceptionTests`, instead of the console.

## Checking Redis

After changing the cache, check it manually against a real Redis:

1. [Run with Aspire](../README.md#run-with-aspire) and wait until all the resources are healthy.
2. Log in and request the opening hours of the `downtown` branch, using [`requests.http`](../requests.http).
3. In the dashboard, open the traces of `library-bff` and confirm that they contain Redis commands, such as `HMGET`, without errors.

## Coverage

```powershell
dotnet test --coverage --coverage-output-format cobertura
```

## Mutation testing

Stryker changes the code and checks whether any test fails. There is one configuration per layer:

```powershell
dotnet tool restore
```

```powershell
dotnet stryker --config-file stryker-config.application.json
```

To test only the files you changed, which is faster and leaves fewer survivors to review, add `--mutate` with a pattern. Repeat the option for more than one pattern:

```powershell
dotnet stryker --config-file stryker-config.application.json --mutate "**/UseCases/Authentication/**/*.cs"
```

Run one configuration at a time. Simultaneous runs share the `stryker-mutant-<n>.txt` files in the temporary folder and interfere with each other: they finish without an error, but the results are not reliable. To run them in parallel, give each one its own copy of the repository and its own folder in the `TEMP` and `TMP` environment variables.

A surviving mutant is not always a gap in the tests: Stryker has already reported as survivors mutants that the tests catch. When a survivor is on a line that a test checks, confirm it before writing another test:

1. Apply the mutation to the code by hand.
2. Run the tests of the layer. If one fails, the mutant is a false survivor.
3. Undo the mutation.
