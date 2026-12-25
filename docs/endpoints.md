# Endpoints

| Method and route | Token | App version | Attestation | PIN |
| --- | :---: | :---: | :---: | :---: |
| `POST /v1/authentication/login` | | ✔ | ✔ | |
| `POST /v1/authentication/refresh` | | ✔ | ✔ | |
| `POST /v1/authentication/logout` | | ✔ | | |
| `GET /.well-known/jwks.json` | | | | |
| `GET /v1/home/physical` | ✔ | | | |
| `GET /v1/home/digital` | ✔ | | | |
| `GET /v1/branches/{branchId}/opening-hours` | ✔ | | | |
| `POST /v1/loans/checkouts` | ✔ | ✔ | | |
| `GET /v1/loans/checkouts/{checkoutId}` | ✔ | ✔ | | |
| `POST /v1/loans/checkouts/{checkoutId}/confirmation` | ✔ | ✔ | | ✔ |
| `POST /v1/loans/{loanId}/renewal` | ✔ | ✔ | | ✔ |
| `POST /v1/sso/ebook-partner/token` | ✔ | | | |
| `GET /health`, `GET /alive` | | | | |

## Organization

```text
Endpoints/Loans
├── LoanGroup.cs                 Base route, version, authorization, and filters
└── V1/RenewLoan
    ├── RenewLoanEndpoint.cs     Route and OpenAPI metadata
    ├── RenewLoanHandler.cs      Conversion between HTTP and the use case
    └── RenewLoanResponse.cs     JSON contract
```

The HTTP contracts are separate from the `Application` types. Renaming an internal property does not change the API.

## Contracts

- `[JsonPropertyName]` defines the public name of each field.
- Required properties use `required` or constructor parameters and appear as required in OpenAPI.
- Nullable properties are omitted when they have no value.

## Validation

The format is validated by attributes, with ASP.NET Core's native validation. In records, `[Required]` uses the `property:` target, but `[Display]` must stay on the parameter, without a target: that is where the ASP.NET Core generator reads the name shown in the message. The keys of the `errors` object use the C# property name.

Rules that depend on data, such as the renewal limit, belong to the use case.

## Authorization

Every endpoint requires a token, even when its group does not call `RequireAuthorization()`. To make one public, call `AllowAnonymous()` and add it to the list in `Endpoint_WhenNotListedAsPublic_ShouldRequireToken`, so that the choice appears in the review.

The same policy applies to addresses that do not exist: without a token, they receive `401` instead of `404`.

## App version

Groups with `RequireClientVersionValidation()` require `Client-Platform` and `Client-Version`. Missing or invalid headers receive `400`, unsupported platforms receive `422`, and old versions receive `426` and the `Minimum-Version` header. The method also adds these responses to the OpenAPI document.

## App attestation

End the definition of an endpoint with `RequireAppAttestation()` to require the `Client-Attestation` header, as in `LoginEndpoint`. The method also adds the header and its failures to the OpenAPI document. The validation is described in [Security](security.md#app-attestation).

## Repeated requests

The app may not receive the response of an operation that succeeded and send it again. The reasons for this design are in [ADR 5](adr/0005-safe-retries-of-checkouts-and-renewals.md).

| Operation | What the app sends | Response to a repeated request |
| --- | --- | --- |
| Checkout creation | `Idempotency-Key` header, with 16 to 64 letters, digits, hyphens, or underscores, such as a UUID | The checkout already created, with its current status |
| Renewal | `currentDueDate` field, with the due date shown to the member | The renewal already made |

The app must generate one key for each checkout the member requests and repeat it only when retrying. Using the key for another book results in `422`, as does a `currentDueDate` that no longer matches the loan.

A repeated checkout confirmation changes nothing, but receives `422`. Query the checkout to find out its status.

## Adding a required header

A new required header affects every client of the endpoint. Besides the validation and its tests, update:

- The OpenAPI document, with an operation transformer, as in `AppAttestationOperationTransformer`.
- `tests/WebApi.Tests.Integration/LibraryBffFixture.cs`: the headers sent by the test clients.
- [`requests.http`](../requests.http): every request to the affected endpoints. No test fails when this file is out of date.
- The [Run section of the README](../README.md#run), when the value must be obtained before the first request.
- The table at the beginning of this guide.

## Feature flags

To turn a whole endpoint on and off, end its definition with `WithFeatureGate(...)`, with a name from `FeatureFlags`, as in `IssueEbookPartnerTokenEndpoint`. With the flag disabled, the endpoint returns `404`; document it with `ProducesProblem`. The endpoint stays in the OpenAPI document, and requests without a token still receive `401`.

The existing flags are in [Security](security.md#feature-flags).

## Versioning

The version is part of the route, except in `/.well-known`, whose address is defined by convention. An incompatible change creates a `V2` folder in the same group and keeps `V1` during the migration.
