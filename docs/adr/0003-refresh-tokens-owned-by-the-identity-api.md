# 3. Refresh tokens owned by the identity API

Status: accepted.

## Context

The access token lasts 30 minutes, and the app must not store the password. Without another credential, the member would have to log in again every time the token expires. A refresh token solves this, but it lasts much longer than the access token and must therefore be stored, revoked, and protected against theft.

The BFF has no storage of its own: Redis is only a cache.

## Decision

- The identity API issues, stores, and replaces the refresh tokens. The BFF relays them without interpreting them and continues to sign the access tokens.
- Each refresh token can be used only once. `POST /v1/authentication/refresh` returns a new one.
- When a token that was already used arrives, the identity API revokes the whole session, with no grace period.
- `POST /v1/authentication/logout` revokes the session.

## Alternatives

- **The BFF stores the tokens in Redis.** Does not change the identity API contract, but turns the cache into a session store: losing its data would log everyone out. The BFF would also need its own atomic replacement and would not notice members blocked by the identity API.
- **Accept a used token for a few seconds.** Tolerates responses lost on the mobile network, but whoever stole the token could use it in that interval without being noticed.

## Consequences

- The BFF remains stateless, and the identity API decides how long a session lasts and who can renew it.
- If the response to a renewal is lost, the app has only the used token, and the member must log in again. For the same reason, the BFF never retries a renewal automatically.
- The app must not send two renewals at the same time.
- Access tokens already issued remain valid until they expire, even after the logout.
- Reuse is detected only when both the member and the thief use the token. Until then, a stolen token works.
