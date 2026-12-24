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

A surviving mutant is not always a gap in the tests: Stryker has already reported as survivors mutants that the tests catch. When a survivor is on a line that a test checks, confirm it before writing another test:

1. Apply the mutation to the code by hand.
2. Run the tests of the layer. If one fails, the mutant is a false survivor.
3. Undo the mutation.
