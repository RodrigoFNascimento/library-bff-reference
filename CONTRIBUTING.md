# Contributing

## Before submitting

```powershell
dotnet build
```

```powershell
dotnet test
```

```powershell
dotnet format --verify-no-changes
```

[Continuous integration](.github/workflows/ci.yml) runs these checks on every pull request and on every push to `main`, on Linux. It also builds the Docker images. [Dependabot](.github/dependabot.yml) opens pull requests with dependency updates every month.

Compiler warnings are treated as errors, except for NuGet vulnerability alerts, which must be evaluated when they appear.

## Conventions

- Everything is in English: types, members, files, messages, routes, and documentation.
- Classes are `internal sealed`, unless another layer needs them.
- Public and internal types and members have XML documentation. Interface implementations do not repeat the contract's documentation.
- Comments explain the reason for a decision, not what the code does.
- Expected failures are returned as `Result`. Exceptions are for defects.
- Tests follow `Subject_WhenCondition_ShouldResult` and the Arrange, Act, and Assert markers.

The detailed rules are in [`CLAUDE.md`](CLAUDE.md) and [`.claude/rules`](.claude/rules), in the format read by Claude Code. The [skills](.claude/skills/README.md) guide specific tasks, such as adding an operation or integrating a new API. The code style that tools can check is in [`.editorconfig`](.editorconfig).

## Adding an operation

1. Model the rule in `Domain`, if there is one.
2. Create the use case folder in `Application/UseCases`, with `Request`, `Handler`, and `Response`.
3. Add the necessary method to the port in `Application/Repositories` and implement it in `Infrastructure/Repositories`.
4. Create the endpoint folder in `WebApi/Endpoints/<Group>/V1/<Operation>` and register it in the group.
5. Add the corresponding route in `tools/SimulatedApis`.
6. Test the rule, the use case, the integration mapping, and the HTTP contract.
7. Add a request to `requests.http` and the route to the table in [Endpoints](docs/endpoints.md).

## Commits

Each commit must contain a single logical change, with the related tests and documentation. Do not mix functional changes with unrelated formatting or refactoring.

Follow [Conventional Commits](https://www.conventionalcommits.org/en/v1.0.0/). After the type, use a short imperative sentence, in lowercase and without a final period, that describes the effect of the change: `feat: add hold cancellation`. If the reason is not evident, explain it in the message body.

Use one of these types:

- `feat`: new behavior.
- `fix`: correction of a defect.
- `refactor`: code change that preserves the behavior.
- `test`: change only in the tests.
- `docs`: change only in the documentation, including the guidance for contributors and agents.
- `build`: dependencies, build, and local orchestration.
- `ci`: continuous integration.
- `chore`: other maintenance that does not change the behavior.

Mark an incompatible change with `!` after the type and explain it in a `BREAKING CHANGE:` footer.

## Pull requests

GitHub automatically loads the [template](.github/PULL_REQUEST_TEMPLATE.md). Each pull request must have a single scope and be reviewable without private context.

Before requesting a review:

1. Check that the description matches the current state of the branch.
2. Review the changed files and remove accidental changes.
3. Run the tests and record the results.
4. Update the affected documentation and ADRs.
5. Report configuration changes, feature flags, and risks under **Notes**.

If new commits change the scope or the behavior, update the description.
