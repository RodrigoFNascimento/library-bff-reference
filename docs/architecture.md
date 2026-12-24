# Architecture

The project follows Clean Architecture. Each layer knows only the layer immediately inside it, and a test in `tests/Architecture.Tests` fails if that changes.

```mermaid
flowchart LR
    App[App] --> WebApi
    subgraph BFF
        WebApi --> Infrastructure --> Application --> Domain
    end
    Infrastructure --> APIs[Downstream APIs]
    Infrastructure --> Redis[(Redis)]
```

The arrows inside the BFF are project references. At runtime, `Application` calls the infrastructure through interfaces that it defines itself.

| Layer | Responsibility | Must not contain |
| --- | --- | --- |
| `Domain` | Rules that would exist without software, such as the fine calculation | Packages, data access, screen text |
| `Application` | Use cases, ports, and cross-cutting policies | HTTP, JSON, Redis |
| `Infrastructure` | Implementation of the ports | Business rules |
| `WebApi` | HTTP contract and application composition | Direct access to the downstream APIs |

## Path of a request

`POST /v1/loans/{id}/renewal` goes through almost every piece:

1. ASP.NET Core validates the token and the body format.
2. The group filter checks the app version.
3. The endpoint creates the `RenewLoanRequest` with the member from the token, never with an identifier sent by the client.
4. `RequiresPinBehavior` validates the PIN before the handler.
5. The handler queries the loans, recognizes a repeated request, and `Loan.GetRenewalRefusal` decides whether the renewal is allowed.
6. The repository sends the new due date to the circulation API.
7. The mapper converts the `Result` into an HTTP response.

## Decisions

Decisions with relevant alternatives are recorded in [`adr`](adr/README.md).
