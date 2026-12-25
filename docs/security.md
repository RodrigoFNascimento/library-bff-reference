# Security

## Login

The app has its own login screen. It sends the username and password to `POST /v1/authentication/login`, over HTTPS, and receives two tokens: an access token, which it sends in the `Authorization: Bearer` header of the other requests, and a refresh token, which renews the session. The app must keep both in the secure storage of the platform (Keystore on Android, Keychain on iOS) and must not store the password.

This login is meant only for the library's own app and does not follow OAuth 2.1. The reasons are in [ADR 2](adr/0002-native-login-with-asymmetric-tokens.md).

## App attestation

The login and the session renewal require the `Client-Attestation` header, with a token in which an attestation provider confirms that the request comes from the genuine app. The app gets the token from the provider, not from the BFF. The reasons are in [ADR 4](adr/0004-app-attestation-at-login-and-refresh.md).

The provider is simulated in `tools/SimulatedApis` and **issues a token to anyone**: it demonstrates the validation, but does not protect anything. `Client-Platform`, `Client-Version`, and `User-Agent` do not identify the app either, because any client can send them.

The BFF checks the signature, algorithm, type, issuer, audience, lifetime, and whether the `sub` claim is one of the apps in `AppAttestation:AppIds`.

| Situation | Response |
| --- | --- |
| Missing header | `400` |
| Invalid token, or token of another app | `403` with the code `security.invalid_app_attestation` |
| Provider keys unavailable, with none in memory | `500` |

On `403`, the app must get a new attestation token and repeat the request once. The refresh token was not used and remains valid.

The keys come from `AppAttestation:JwksUrl`, which must use HTTPS outside development, and stay in memory. A token signed with an unknown key is rejected, but makes the BFF download the keys again in the background, at most once every five minutes. The provider must therefore publish a new key before using it.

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

### Replacing the signing certificate

`Jwt:AdditionalPublicCertificates` lists the paths of public certificates, in PEM or DER, whose tokens are also accepted. Their keys are published in `/.well-known/jwks.json` too. With it, the certificate can be replaced without invalidating the tokens in use. Finish each step on all instances before starting the next:

1. Add the public part of the new certificate to `Jwt:AdditionalPublicCertificates`. From here on, every instance accepts the tokens that the new one will sign.
2. Point `Jwt:SigningCertificate` to the new certificate, and replace the path from step 1 with the public part of the old one.
3. Wait for the last token signed by the old certificate to expire: `Jwt:LifetimeSeconds`, plus 30 seconds of tolerance. Then remove the old certificate from the list.

If the private key was exposed, do not follow these steps: whoever has it can sign tokens for as long as the old certificate is accepted. Replace the certificate at once, without adding the old one to the list. The access tokens in use stop being valid, and the app must renew the sessions.

## SSO

`POST /v1/sso/ebook-partner/token` issues a token signed with RSA. The partner needs only the public certificate to validate it. The member is identified by an HMAC pseudonym, which does not reveal the internal identifier.

In development, `UseEphemeral` creates an in-memory certificate on each run. In other environments, provide a `.pfx` or `.pem` file in `FilePath`.

## PIN

The PIN has only four digits, so limiting the attempts is what protects it. The PIN API counts the attempts and blocks the card, because the BFF has no storage of its own. While the card is blocked, even the correct PIN receives `429` with the code `security.authentication_temporarily_blocked`, the same as a blocked login.

The simulated API blocks the card for one minute after five consecutive invalid PINs. A real one should block it for longer.

## Feature flags

| Flag | Effect when disabled |
| --- | --- |
| `AppAttestation` | The login and the session renewal accept requests from any client |
| `EbookPartnerSso` | `POST /v1/sso/ebook-partner/token` returns `404` to authenticated members |
| `PinValidation` | The PIN is not checked |
| `TelemetryEnrichment` | App and session data is not added to spans |

`AppAttestation` and `PinValidation` are security controls. Disable them only in test environments.

`EbookPartnerSso` makes it possible to interrupt the integration, for example during an incident at the partner. Tokens already issued remain valid until they expire, and the `Sso:EbookPartner` settings are still required.

A flag that is missing from the configuration is disabled. The flags are in the `FeatureManagement` section, and an environment variable such as `FeatureManagement__EbookPartnerSso` overrides the value.

## Secrets

`appsettings.json` contains the secrets empty, and the application does not start until they are provided. In development, `ApplicationCredentials:Password` and `Sso:EbookPartner:PseudonymKey` come from the .NET user secrets, which stay outside the repository; the [README](../README.md#run) shows how to set them. In other environments, use variables such as `Jwt__SigningCertificate__Password` or a secret vault.

## Proxies

`X-Forwarded-For` and `X-Forwarded-Proto` are accepted only from the host itself. When publishing behind a proxy, configure `KnownProxies` or `KnownIPNetworks` with its addresses.
