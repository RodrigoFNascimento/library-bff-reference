# 2. Native login with asymmetrically signed tokens

Status: accepted.

## Context

The only client of the BFF is the library app, published for Android and iOS by the same organization. The login screen must be part of the app. In addition, other applications must be able to validate the member's token, which was signed and encrypted with keys that only the BFF could know.

## Decision

- Receive the username and password in `POST /v1/authentication/login` and respond with the access token.
- Sign the token with RS256 and publish the public key in `/.well-known/jwks.json`.
- Do not encrypt the token, because whoever validates it must be able to read it.

## Alternatives

- **OAuth 2.1 authorization code flow with PKCE.** It is the standard for mobile apps, and the app never sees the password. However, the login happens on a web page in the system browser, not on a native screen.
- **Shared key.** It is simpler, but any application able to validate a token could also forge one.

## Consequences

- The login does not comply with OAuth 2.1, which has no flow in which the app itself collects the password. The token follows the RFC 9068 format and is sent as a *bearer token*.
- The app handles the password and must neither store nor log it.
- The endpoint must not be offered to third-party apps. If one needs to log members in, or if social login or single sign-on becomes necessary, revisit this decision.
- The token is readable by whoever holds it and must not contain personal data.
