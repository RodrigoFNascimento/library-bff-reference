# 1. BFF with Clean Architecture

Status: accepted.

## Context

The app needs data from eight internal APIs. They use their own contracts and codes, and not all of them are available at the same time.

## Decision

Create a BFF dedicated to the app, divided into Domain, Application, Infrastructure, and WebApi, with dependencies pointing toward the domain.

## Alternatives

- **The app calls each API.** Eliminates a service, but exposes internal contracts, multiplies requests over the mobile network, and requires publishing a new app version for every change.
- **A gateway with no code of its own.** Solves routing and authentication, but does not aggregate data or apply rules.
- **A BFF in a single project.** Has fewer files and is suitable when there are few integrations. Here, the separation allows rules and use cases to be tested without HTTP and prevents external contracts from spreading.

## Consequences

- Changes in a downstream API stay restricted to `Infrastructure`.
- A simple operation still requires files in several layers.
- The BFF is one more service to operate, and it can fail. Resilience and observability are no longer optional.
