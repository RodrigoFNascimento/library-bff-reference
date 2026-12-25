# Adaptation guide

This repository is a reference, not a framework. Copy what solves a problem in your project and discard the rest.

## What to keep and what to replace

| Piece | Keep it if | Otherwise |
| --- | --- | --- |
| Four layers | You have your own rules or several integrations | Use a single project |
| MediatR and behaviors | There are policies common to many use cases | Inject the handlers directly |
| HTTP resilience | There are network dependencies | Remove `ExternalApis` |
| Login, refresh, and logout endpoints | The only client is your own app | Use OAuth 2.1 with your identity provider and validate its tokens |
| JWKS | Another application validates the token | Remove the `Discovery` folders |
| SSO | A partner needs to recognize the user | Remove the `Sso` folder, `SsoTokenIssuer`, and the `EbookPartnerSso` flag |
| App attestation | The client is an installed app, published in a store | Remove `RequireAppAttestation`, the `AppAttestation*` types, their settings, and the flag |
| App version validation | The client is an installed app | Remove the filter |
| Redis | There is more than one instance | Use the in-memory cache |
| Aspire | You want to start all the pieces together and see their telemetry locally | Remove `tools/AppHost`, `aspire.config.json`, and the `aspire.cli` tool |

MediatR is pinned to version 12.5.0, the last one before the change to a commercial license. Evaluate the license before updating. Dependabot also ignores the later versions, in [`dependabot.yml`](../.github/dependabot.yml).

## Replacing the domain

1. Rename `LibraryBff.slnx` and adjust `tests/Architecture.Tests`, which uses the file to locate the root.
2. Replace the `Domain` types and then the use cases. The compiler shows what is missing.
3. Update the ports, the repositories, and the simulated APIs.
4. Replace the names `library-bff` and `library-app` in the settings, in Compose, in `tools/AppHost`, and in `CacheSettings.InstanceName`.
5. Rewrite the glossary.
6. Update `CLAUDE.md`, which describes the context of this repository, and the examples in the repository's own skills.

## Before production

- Generate new secrets and store them in a vault.
- Provide the signing certificates.
- Replace the simulated attestation provider with a real one, such as Firebase App Check: point `AppAttestation` at it and confirm that its tokens have the claims checked by `AppAttestationService`. Before requiring the token from apps already published, measure how many requests would be rejected.
- Decide how to serve genuine devices that the provider cannot attest, such as Android devices without Google services.
- Set `Library:TimeZone` to the IANA identifier of your time zone, such as `America/New_York`. The application does not start without it.
- Configure the trusted proxies and `AllowedHosts`.
- Define how long a session lasts in your identity API. In the simulated one, sessions do not expire.
- Decide on access token revocation and rate limiting, which are not implemented here.
- Review the timeouts based on the real latency of your APIs.
