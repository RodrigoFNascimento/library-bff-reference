# Library BFF Reference

A .NET 10 reference API for the app of a fictional public library. The domain is deliberately simple: what matters here is the structure of a *backend for frontend* (BFF), ready to be studied or adapted to other projects.

The only client of the BFF is the library's own app, for Android and iOS, used by the library members. The BFF receives requests from the app, queries eight internal APIs, and returns responses shaped for each screen. The internal APIs are simulated in this repository, so nothing external is needed to run it.

## Run

Requirement: .NET 10 SDK or later, with the ASP.NET Core 10 runtime.

Once per machine, store the development secrets. Replace `<password>` with the value of `ClientSecret` in [`LibraryData.cs`](tools/SimulatedApis/LibraryData.cs), and `<key>` with any text, which is used to generate the member pseudonyms:

```powershell
dotnet user-secrets set "ApplicationCredentials:Password" "<password>" --project src/WebApi
dotnet user-secrets set "Sso:EbookPartner:PseudonymKey" "<key>" --project src/WebApi
```

In one terminal, start the simulated APIs:

```powershell
dotnet run --project tools/SimulatedApis
```

In another, start the BFF:

```powershell
dotnet run --project src/WebApi
```

Open <http://localhost:5080/swagger> or use the ready-made requests in [`requests.http`](requests.http).

The login requires an [app attestation](docs/security.md#app-attestation) token. In `requests.http`, run "Get an app attestation token" first. In Swagger, get one from the simulated provider and paste the `token` value in the `Client-Attestation` header:

```powershell
Invoke-RestMethod http://localhost:5090/app-attestation/token -Method Post -ContentType "application/json" -Body '{"appId":"library-app-android"}'
```

### Run with Aspire

[Aspire](https://aspire.dev) starts the simulated APIs, Redis, and the BFF with a single command, and opens a dashboard with their state, logs, and traces. It requires a running container engine, such as Docker Desktop, for Redis. The BFF uses the same user secrets as above.

```powershell
dotnet tool restore
dotnet aspire run
```

The addresses do not change: the BFF is still at <http://localhost:5080/swagger>. Stop the processes started manually before running this command, because they use the same ports.

When updating Aspire, change the `Aspire.Hosting.*` packages in [`AppHost.csproj`](tools/AppHost/AppHost.csproj) and `aspire.cli` in [`dotnet-tools.json`](dotnet-tools.json) to the same version. Dependabot groups the packages in one pull request, but does not change the tool.

`AppHost` is in `tools/` because it is only used for local development: nothing in `src/` depends on it, and it is not deployed. There is no `ServiceDefaults` project, common in Aspire templates, because the BFF is the only real service and already configures its own telemetry, health checks, and resilience. Consider one if a second service needs the same setup.

### Run with Docker Compose

To run everything in containers, including Redis, provide the same values in environment variables, because the containers do not read the user secrets:

```powershell
$env:ApplicationCredentials__Password = "<password>"
$env:Sso__EbookPartner__PseudonymKey = "<key>"
docker compose up --build
```

### Demo data

| User | Password | PIN | Situation |
| --- | --- | --- | --- |
| `ana` | `reading123` | `1234` | On-time, overdue, and reserved loans; a fine and holds |
| `bruno` | `reading123` | `4321` | One loan that has reached the renewal limit |
| `carla` | `reading123` | `9999` | Blocked card |
| `diego` | `reading123` | `2468` | No loans |

| Book | Checkout result |
| --- | --- |
| `common-book` | Approved |
| `rare-book` | Requires a PIN |
| `reference-work` | Denied |

The only registered branch is `downtown`.

## What this project demonstrates

| Topic | Where to look |
| --- | --- |
| Layers and dependency rules | [Architecture](docs/architecture.md) |
| Use cases with a request dispatcher and behaviors | [Use cases](docs/use-cases.md) |
| Endpoints, validation, filters, and OpenAPI | [Endpoints](docs/endpoints.md) |
| Expected failures without exceptions | [Error handling](docs/errors.md) |
| HTTP integration, authentication, and resilience | [Integrations](docs/integrations.md) |
| Login, session renewal, app attestation, signed JWT, SSO, and PIN | [Security](docs/security.md) |
| Masked logs, traces, and health checks | [Observability](docs/observability.md) |
| Unit, architecture, and integration tests | [Testing](docs/testing.md) |

To use this repository as a starting point, follow the [adaptation guide](docs/adaptation.md). The complete documentation is in the [index](docs/README.md).

## Claude Code

The repository is configured for [Claude Code](https://code.claude.com/docs): [`CLAUDE.md`](CLAUDE.md) gathers the general guidance, [`.claude/rules`](.claude/rules) contains rules applied according to the file being edited, and [`.claude/skills`](.claude/skills/README.md) contains skills for specific tasks. Most of them are the repository's own; the index lists the origin and license of the others. [`.claude/settings.json`](.claude/settings.json) allows the build, test, and format commands without a prompt and blocks reading local secrets.

## Structure

```text
src/Domain            Library rules, with no dependencies
src/Application       Use cases and ports
src/Infrastructure    Integrations, cache, tokens, and telemetry
src/WebApi            HTTP contract
tools/SimulatedApis   Simulated internal APIs
tools/AppHost         Local orchestration with Aspire
tests                 One test project per layer, plus architecture and integration
```

## Language

Everything is written in English: code, routes, JSON fields, messages, and documentation. The [glossary](GLOSSARY.md) defines the domain terms.

## License

Use this repository for anything you want, with or without credit, under the [MIT-0 license](LICENSE). Third-party skills in `.claude/skills` keep their own licenses, listed in their [index](.claude/skills/README.md#licenses).
