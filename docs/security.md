# Security

## Login

The app has its own login screen. It sends the username and password to `POST /v1/authentication/login`, over HTTPS, and receives two tokens: an access token, which it sends in the `Authorization: Bearer` header of the other requests, and a refresh token, which renews the session. The app must keep both in the secure storage of the platform (Keystore on Android, Keychain on iOS) and must not store the password.

This login is meant only for the library's own app and does not follow OAuth 2.1. The reasons are in [ADR 2](adr/0002-native-login-with-asymmetric-tokens.md).

## Access token

The member's token is a JWT signed with RS256, in the format of RFC 9068 (`at+jwt`). It is not encrypted: do not add personal data to it. Issuer, audience, type, lifetime, and algorithm are checked on each request.

The access token cannot be revoked: it is valid until it expires, even after the logout. A real project should evaluate whether its lifetime, in `Jwt:LifetimeSeconds`, is short enough.

The `sid` claim identifies the session and does not change when the session is renewed.

## Refresh token

`POST /v1/authentication/refresh` exchanges the refresh token for a new access token and a new refresh token. It does not require an access token, which has usually expired by then.

The refresh token is opaque and belongs to the identity API, which stores it, replaces it, and defines how long the session lasts. The BFF only relays it. The reasons are in [ADR 3](adr/0003-refresh-tokens-owned-by-the-identity-api.md).

Each refresh token can be used only once. Sending a used token again revokes the session, because it may have been stolen. The app must therefore:

1. Replace the stored refresh token as soon as it receives the response.
2. Send only one renewal at a time, and make the other requests wait for it.
3. Show the login screen when it receives `401` with the code `security.invalid_refresh_token`. Other failures, such as `500`, do not mean that the session has ended.

`POST /v1/authentication/logout` revokes the session. It returns `204` even when the token is unknown, so the app can repeat it without risk. The app must also delete both tokens from the device.

### Validating the token in another application

The public key is in `/.well-known/jwks.json`, in the format of RFC 7517. The application that validates the token must:

1. Find the key whose `kid` is the same as in the token header. When there is none, download the document again.
2. Check the signature, accepting only `RS256`.
3. Check that `iss` and `aud` are `library-bff`, that the `typ` header is `at+jwt`, and that the token has not expired.

### Signing certificate

`Jwt:SigningCertificate` accepts the same options as the SSO certificate, but use a different certificate for each one. All instances must share it. With `UseEphemeral`, the key changes on each run and the tokens already issued stop being valid.

Only one key is published at a time. Replacing the certificate therefore invalidates the access tokens in use, and the app must renew the sessions.

## SSO

`POST /v1/sso/ebook-partner/token` issues a token signed with RSA. The partner needs only the public certificate to validate it. The member is identified by an HMAC pseudonym, which does not reveal the internal identifier.

In development, `UseEphemeral` creates an in-memory certificate on each run. In other environments, provide a `.pfx` or `.pem` file in `FilePath`.

## Feature flags

| Flag | Effect when disabled |
| --- | --- |
| `EbookPartnerSso` | `POST /v1/sso/ebook-partner/token` returns `404` to authenticated members |
| `PinValidation` | The PIN is not checked |
| `TelemetryEnrichment` | App and session data is not added to spans |

`PinValidation` is a security control. Disable it only in test environments.

`EbookPartnerSso` makes it possible to interrupt the integration, for example during an incident at the partner. Tokens already issued remain valid until they expire, and the `Sso:EbookPartner` settings are still required.

A flag that is missing from the configuration is disabled. The flags are in the `FeatureManagement` section, and an environment variable such as `FeatureManagement__EbookPartnerSso` overrides the value.

## Secrets

`appsettings.json` contains the secrets empty, and the application does not start until they are provided. In development, `ApplicationCredentials:Password` and `Sso:EbookPartner:PseudonymKey` come from the .NET user secrets, which stay outside the repository; the [README](../README.md#run) shows how to set them. In other environments, use variables such as `Jwt__SigningCertificate__Password` or a secret vault.

## Proxies

`X-Forwarded-For` and `X-Forwarded-Proto` are accepted only from the host itself. When publishing behind a proxy, configure `KnownProxies` or `KnownIPNetworks` with its addresses.
