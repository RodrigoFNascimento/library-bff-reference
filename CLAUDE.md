# Repository Instructions

## Organization

- This file contains the general guidance and is loaded in every session. Specific rules are in `.claude/rules`, one file per scope, with the applicable files in `paths`.
- Rules with `paths` are loaded when you read, create, or edit a matching file with the file tools. When changing files through shell commands, read the relevant rule first.
- Skills are in `.claude/skills`; the [index](.claude/skills/README.md) records the origin and license of each one. Use the ones relevant to the task, even if the request does not mention them.
- Third-party skills are complementary: in case of conflict, this file and the rules in `.claude/rules` prevail.
- Do not duplicate rules across files.

## Repository Context

This repository contains a reference BFF, implemented in .NET 10, for the app of a fictional public library. It serves as an example for other projects: prefer clear solutions that are easy to adapt, and do not include names, contracts, or data from real companies. The downstream APIs are simulated in `tools/SimulatedApis`.

The only client of the BFF is the library's own app, for Android and iOS, with native screens. Its end users are the library members. No published version of the app exists.

Write everything in English: code, routes, JSON fields, messages, comments, documentation, and file names.

## Before Changing the Code

- Read `README.md` to learn the project's purpose, structure, configuration, and commands.
- Use `docs/README.md` to locate the guidance relevant to the task. Read the applicable guides, not every document indiscriminately.
- Read `docs/architecture.md` to understand the layer boundaries, flows, and security rules.
- When creating or changing endpoints, follow `docs/endpoints.md`.
- When creating or changing a use case, see `docs/use-cases.md`.
- When creating or changing a repository contract or an external integration, see `docs/integrations.md` and update `tools/SimulatedApis` when the simulated contract changes.
- See `docs/testing.md` when choosing and running tests.
- See `docs/integrations.md` for authentication and resilience, `docs/observability.md` for telemetry, masking, and health checks, `docs/errors.md` for failures and exceptions, and `docs/security.md` for tokens, PIN, and feature flags when a change affects these behaviors.

## Efficient Navigation

- Reuse files and results already read in the session while they are still current. Start with the indicated file or symbol and read only the relevant sections of the guides and code; widen the context when necessary to understand and validate the flow.
- Initially restrict searches to the layer and context involved. For endpoints, start in `src/WebApi/Endpoints`; for use cases, in `src/Application/UseCases`; for contracts and integrations, in `src/Application/Repositories` and `src/Infrastructure/Repositories`. Locate the corresponding tests in `tests/` and confirm that they are included in the solution when relevant.
- When surveying all DTOs, also search for type declarations inside files with other names or several types; do not limit yourself to `*Request.cs` and `*Response.cs` files. When enumerating results, do not treat truncated output as a complete search.
- First read the paths or excerpts found, then expand to the affected consumers and boundaries. Do not repeat broad searches or load entire files when excerpts are enough; this does not replace checking all relevant contracts and behaviors.

## Workflow

- Before editing, locate an existing implementation and the tests for the same layer or behavior. Follow the established pattern, unless the task explicitly requires an architectural change.
- After creating or moving files, including tests, check the paths and the persisted content; do not leave accidental empty files or leftover copies. Preserve unrelated preexisting files.
- Keep changes focused. Do not make broad refactorings, dependency updates, or contract changes that were not requested.
- For changes that cross layers, modify public contracts, or affect security or operations, understand the complete flow, update the affected tests and documentation, and validate each boundary.
- Proactively evaluate whether a change introduces or revises an architectural decision and apply the criteria in `docs/adr/README.md`.
- When a confirmed decision meets the criteria, create the ADR together with the change. If the decision or its justification is not clear, ask instead of inventing it.
- To replace an accepted decision, record a new ADR instead of erasing its history.
- If a pattern or requirement cannot be determined from the code, tests, documentation, or recorded decisions, ask instead of inventing a behavior.
- When changing an implementation pattern, update the corresponding guide and the links in `docs/README.md` when necessary.

## Commit Workflow

- Treat the [Commits section in `CONTRIBUTING.md`](CONTRIBUTING.md#commits) as the official source of the commit rules for Claude and for developers. Read and follow it before creating commits; do not duplicate or replace the message format or commit standards here.
- Create commits only when the user asks. Keep each commit focused on one logical change, following the atomic commit guidance in `CONTRIBUTING.md`.
- Before preparing or creating a commit, check `git status` and the relevant diffs. Stage only the changes within the requested scope, preserving existing and unrelated changes, staged or not.
- Review the staged diff and confirm that the commit message follows the official format.
- Do not push commits unless the user explicitly asks. Amend or rebase only when explicitly requested and allowed by `CONTRIBUTING.md`.

## Implementation Rules

- Preserve the dependency direction: `WebApi` adapts HTTP, `Application` coordinates use cases, `Domain` contains the core rules, and `Infrastructure` implements external integrations.
- Keep business rules out of endpoints and HTTP handlers. Keep calls to external services in `Infrastructure`, using the existing contracts.
- Follow the established patterns, libraries, and conventions. Prefer focused changes and avoid unnecessary abstractions or dependencies.
- Do not add dependencies whose current versions require a commercial license, and do not pin the last free version of one as a workaround: someone may update it later. Prefer an alternative with a permissive license or, when only a small part is needed, the repository's own code.
- For DTOs in any layer, follow the conventions in [`csharp-classes.md`](.claude/rules/csharp-classes.md).
- For regular expression patterns known at compile time, use `[GeneratedRegex]`; follow `docs/regex-conventions.md` for the rationale and for dynamic cases.
- Log each failure exactly once, at the point where the flow decides how to handle it. When a handler propagates a failed `Result`, let `LoggingBehavior` log it and do not add redundant local logs. Log failures that are recovered or consumed without propagation at the point of handling; before removing or moving a log, trace the flow to the effective log entry.
- Write acronyms in uppercase in logs, messages, and documentation (for example, API, PIN, JWT, and SSO). Preserve code naming rules in identifiers such as variables, properties, classes, and methods; do not rename them just to capitalize an acronym.
- When calling methods, name positional arguments whose meaning is not evident, especially numeric and boolean values; keep arguments positional when the name or context already makes them clear, and do not name all of them indiscriminately (for example, `AuthenticateAsync(bypassCache: true, cancellationToken)`). Prefer laying out long calls or calls with several arguments vertically, with each argument on its own line and the call and parentheses neatly organized. Use 120 characters per line as a reference, not as a target or a reason for artificial breaks.
- Name variables that store `FluentResults.Result` after the producing method, in camelCase followed by `Result`; omit `Async` from asynchronous methods (for example, `GetLoansAsync()` in `getLoansResult`). Avoid generic names such as `result` or `response` when the producing method identifies the operation.
- In methods that return `Result<T>`, return the value directly instead of `Result.Ok(value)` when FluentResults offers an applicable implicit conversion. Keep `Result.Ok()` for results without a value, and use the wrapper when the implicit conversion does not apply or when the result must be built explicitly. Likewise, return `new Error(...)` directly instead of `Result.Fail<T>(new Error(...))`, and, when there is no other step, use `Map` after `Result.Merge(...)` instead of checking `IsFailed` and rebuilding the result.
- Return expected failures as `Result`. Do not read `Value` without checking `IsFailed`.
- Get the date and time from `TimeProvider` and pass the `CancellationToken` on to asynchronous operations.
- Encode the values used in downstream API URL paths with `Segment(...)`.
- When creating a sensitive property, include its name in `SensitiveLogProperties`.
- Preserve HTTP contracts, versioning, authentication, authorization, timeouts, retries, and other operational policies. Update the tests and documentation when they are affected.
- Never include secrets, credentials, tokens, private certificates, or personal data in code, tests, logs, or documentation.
- Do not invent requirements, contracts, settings, or test results. Flag questions that cannot be resolved from the code or documentation.

## Validation

After code changes, run the relevant validations. For the complete solution:

```powershell
dotnet build LibraryBff.slnx
dotnet test LibraryBff.slnx --no-build
```

- When creating or changing unit tests in `tests/Domain.Tests.Unit`, `tests/Application.Tests.Unit`, `tests/Infrastructure.Tests.Unit`, or `tests/WebApi.Tests.Unit`, run Stryker.NET for the associated production project, using the commands in `docs/testing.md`. Run only the affected target. Skip the run when the change provably cannot alter the mutation test results, such as a refactoring that preserves inputs and assertions; state the reason. When in doubt, run Stryker.
- Review the surviving mutants related to the behavior covered by the changed tests and fix relevant gaps. Do not investigate mutants unrelated to the change or impose a global mutation score limit.
- Stryker is a validation the agent performs after relevant test changes; it is not a mandatory manual step.

Report which validations were run and their results. Do not claim that builds or tests passed without having run them.

## Checking Diagnostics

- When fixing diagnostics, refactoring, or writing code, proactively check all diagnostics available in the environment, including informational messages.
- Check all remaining diagnostics; do not limit yourself to errors and warnings or rely only on the diagnostic result of one file.
- `dotnet build` does not show informational messages. List them with `dotnet format LibraryBff.slnx --no-restore --verify-no-changes --severity info`. The severities are configured in `.editorconfig`; do not change them to silence a diagnostic.
- During the task, fix errors, warnings, and informational messages introduced by the code you created or changed when the recommended fix can be applied to the code. Preserve behavior and report any concrete reason that prevents the fix.
- Do not update dependencies unrelated to the change just because you detect preexisting warnings; report them without widening the scope.
- Do not declare the diagnostics resolved until you have checked the remaining messages.
