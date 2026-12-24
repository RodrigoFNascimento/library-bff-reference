# Architecture decision records

An ADR (*Architecture Decision Record*) records a relevant decision and its reasons, so that future changes can respect or revisit the original context.

## When to create one

Create an ADR when the decision meets all three criteria:

1. **It is hard to reverse:** changing direction later would have a significant cost.
2. **It is hard to understand without context:** whoever reads the code will probably ask why.
3. **It resulted from a real choice:** there were reasonable alternatives.

Do not record routine fixes, local refactorings, or easily reversible choices.

## How to record one

- Record only confirmed decisions. If the reason is not clear, ask instead of inventing it.
- Name the file with sequential numbering and `kebab-case`, such as `0002-cache-strategy.md`.
- Explain the context, the choice, and the reasons. Include alternatives and consequences when they help in understanding the decision.
- Do not rewrite an accepted decision. Create a new ADR that replaces it and update the status of the previous one.

## Decisions

- [1. BFF with Clean Architecture](0001-bff-with-clean-architecture.md)
- [2. Native login with asymmetrically signed tokens](0002-native-login-with-asymmetric-tokens.md)
- [3. Refresh tokens owned by the identity API](0003-refresh-tokens-owned-by-the-identity-api.md)
- [4. App attestation at login and refresh](0004-app-attestation-at-login-and-refresh.md)
- [5. Safe retries of checkouts and renewals](0005-safe-retries-of-checkouts-and-renewals.md)
