# Security

## Login

The app has its own login screen. It sends the username and password to `POST /v1/authentication/login`, over HTTPS, and receives an access token, which it sends in the `Authorization: Bearer` header of the other requests. The app must keep the token in the secure storage of the platform (Keystore on Android, Keychain on iOS) and must not store the password.

This login is meant only for the library's own app and does not follow OAuth 2.1. The reasons are in [ADR 2](adr/0002-native-login-with-asymmetric-tokens.md).

## Access token

The member's token is a JWT signed with RS256, in the format of RFC 9068 (`at+jwt`). It is not encrypted: do not add personal data to it. Issuer, audience, type, lifetime, and algorithm are checked on each request.

There is no *refresh token* or revocation: the token is valid until it expires. A real project should evaluate both.

### Validating the token in another application

The public key is in `/.well-known/jwks.json`, in the format of RFC 7517. The application that validates the token must:

1. Find the key whose `kid` is the same as in the token header. When there is none, download the document again.
2. Check the signature, accepting only `RS256`.
3. Check that `iss` and `aud` are `library-bff`, that the `typ` header is `at+jwt`, and that the token has not expired.

### Signing certificate

`Jwt:SigningCertificate` accepts the same options as the SSO certificate, but use a different certificate for each one. All instances must share it. With `UseEphemeral`, the key changes on each run and the tokens already issued stop being valid.

Only one key is published at a time. Replacing the certificate therefore invalidates the tokens in use, and the members must log in again.

## SSO

`POST /v1/sso/ebook-partner/token` issues a token signed with RSA. The partner needs only the public certificate to validate it. The member is identified by an HMAC pseudonym, which does not reveal the internal identifier.

In development, `UseEphemeral` creates an in-memory certificate on each run. In other environments, provide a `.pfx` or `.pem` file in `FilePath`.

## Feature flags

| Flag | Effect when disabled |
| --- | --- |
| `PinValidation` | The PIN is not checked |
| `TelemetryEnrichment` | App and session data is not added to spans |

`PinValidation` is a security control. Disable it only in test environments.

## Secrets

`appsettings.json` contains the secrets empty, and the application does not start until they are provided. In development, `ApplicationCredentials:Password` comes from the .NET user secrets, which stay outside the repository; the [README](../README.md#run) shows how to set it. The `PseudonymKey` in `appsettings.Development.json` is public and serves only local runs. In other environments, use variables such as `Jwt__SigningCertificate__Password` or a secret vault.

## Proxies

`X-Forwarded-For` and `X-Forwarded-Proto` are accepted only from the host itself. When publishing behind a proxy, configure `KnownProxies` or `KnownIPNetworks` with its addresses.
