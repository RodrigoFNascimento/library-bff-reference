---
name: add-operation
description: "Use to add an operation to the BFF or change an existing one across layers: a new endpoint, a new use case, or a new field or rule that reaches the HTTP contract. Covers every place to update, from the domain rule to the tests, the simulated APIs, and the documentation. For a change limited to a downstream integration, use implement-downstream-integration."
---

# Add an operation to the BFF

Use this skill when a change crosses the layers and reaches the HTTP contract. It organizes the work and lists what is easy to forget; the guides hold the rules. When changing an existing operation, apply only the steps it affects.

## Define the operation

1. Identify the method, route, input, response, and failures of the operation, and which group it belongs to.
2. Answer these questions from the request, the code, or the documentation. Ask about the ones that remain open and change the contract, the security, or the behavior:
   - Is it public, or does it require a token? Does it require the PIN, the app version, or the app attestation?
   - Can the app repeat the request without causing a second effect? See [Repeated requests](../../../docs/endpoints.md#repeated-requests).
   - When it combines several sources, which ones are optional? This is a product decision; see [Aggregation and partial failure](../../../docs/use-cases.md#aggregation-and-partial-failure).
   - Does it need a feature flag?
   - Does it break the contract of an existing version? See [Versioning](../../../docs/endpoints.md#versioning).
3. Choose the most similar existing operation as a model, starting from the list in [Use cases](../../../docs/use-cases.md), and read it in every layer, including its tests.

## Implement from the inside out

Follow the steps of [Adding an operation](../../../CONTRIBUTING.md#adding-an-operation), with the guide for each layer:

| Layer | Guide |
| --- | --- |
| `Domain` and `Application` | [Use cases](../../../docs/use-cases.md) and [Error handling](../../../docs/errors.md) |
| `Infrastructure` and `tools/SimulatedApis` | [Integrations](../../../docs/integrations.md); when the downstream contract comes from an OpenAPI document, use [implement-downstream-integration](../implement-downstream-integration/SKILL.md) for this part |
| `WebApi` | [Endpoints](../../../docs/endpoints.md) |
| `tests` | [Testing](../../../docs/testing.md) |

Take the member from the token, never from an identifier sent by the client.

## Check what is easy to forget

No compiler error reveals these omissions, and most of them do not fail a test either:

- [ ] The endpoint is registered in its group, and a new group is mapped in `src/WebApi/Program.cs`.
- [ ] The endpoint declares every status it can return, including those of the errors propagated by the use case.
- [ ] A protected endpoint is in the cases of `ProtectedEndpoint_WhenTokenIsMissing_ShouldReturn401`. A public one is in the list of `Endpoint_WhenNotListedAsPublic_ShouldRequireToken`.
- [ ] [`requests.http`](../../../requests.http) has a request for the operation.
- [ ] The table at the beginning of [Endpoints](../../../docs/endpoints.md) has the route and its requirements.
- [ ] Sensitive properties are in `SensitiveLogProperties`.
- [ ] New settings and feature flags are in every place listed in [`configuration.md`](../../rules/configuration.md).
- [ ] New domain terms are in the [glossary](../../../GLOSSARY.md).
- [ ] A decision that meets the [ADR criteria](../../../docs/adr/README.md#when-to-create-one) is recorded.

## Validate and report

1. Run the validations in [`CLAUDE.md`](../../../CLAUDE.md#validation), including Stryker for the layers whose unit tests changed, and check the diagnostics.
2. Confirm the generated OpenAPI document: route, required fields, nullability, and statuses.
3. Report the contract created, the decisions made, the validations run with their results, and the open questions.
