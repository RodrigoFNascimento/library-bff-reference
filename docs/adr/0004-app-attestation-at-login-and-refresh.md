# 4. App attestation at login and refresh

Status: accepted.

## Context

The login must not be offered to third-party apps ([ADR 2](0002-native-login-with-asymmetric-tokens.md)), but nothing prevented any program from calling it. The version headers and the `User-Agent` are plain text that any client can send.

This repository is a reference and will not be published in an app store, so it cannot depend on a real attestation provider.

## Decision

- Require, in `POST /v1/authentication/login` and `POST /v1/authentication/refresh`, a token in which an attestation provider confirms that the request comes from the genuine app.
- Validate the token in the BFF, using only the public keys of the provider, as with Firebase App Check.
- Simulate the provider in `tools/SimulatedApis`. The validation in the BFF is real.
- Reject the request when the keys of the provider are unavailable.

## Alternatives

- **A key or certificate shipped in the app.** It is simpler, but anyone can extract it from the installed app and use it.
- **Validate Play Integrity and App Attest directly.** Eliminates the intermediary and can tie the proof to a specific request, but requires two integrations and storage for challenges and device keys, which the BFF does not have ([ADR 3](0003-refresh-tokens-owned-by-the-identity-api.md)).
- **Require the token on every request.** Closes the interval between renewals, but makes every screen depend on the attestation. Renewing the session already repeats the check whenever the access token expires.

## Consequences

- The simulated provider issues a token to anyone. The repository demonstrates the validation, but is not protected by it.
- Even with a real provider, attestation reduces abuse but does not eliminate it: the genuine app can be automated.
- The attestation token can be reused until it expires, and an access token taken from the app works in any client.
- With the keys unavailable and none in memory, no one can log in or renew a session.
- The logout does not require attestation, so that a session can always be ended.
