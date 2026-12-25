# Use cases

Each operation has a folder in `Application/UseCases` with three types: `Request`, `Handler`, and, when there is a return value, `Response`. `ISender` delivers the request to the handler.

Where to start reading:

- `Loans/RenewLoan`: domain rule, PIN, and write.
- `Home/Physical`: parallel aggregation with an optional source.
- `Checkouts`: multi-step flow, completed with the PIN when required.

## Request dispatcher

The types in `Application/Messaging` deliver each request to its handler, through the behaviors. `AddApplication` finds and registers the handlers, so a new use case needs no registration. Each request must have exactly one handler; `DependencyInjectionTests` checks this.

The dispatcher is the repository's own code because the later versions of MediatR, the usual library for this, have a commercial license, and the use cases need only a small part of it. It does not support notifications or streams.

## Behaviors

The behaviors wrap every handler, in this order, from outermost to innermost:

| Behavior | Role |
| --- | --- |
| `EnrichesSpanBehavior` | Marks the span as an error only on unexpected failures |
| `LoggingBehavior` | Logs failures; expected ones as warnings, unexpected ones as errors |
| `RequiresPinBehavior` | Validates the PIN of requests that inherit from `RequiresPin` |

To require a PIN in a new operation, just inherit from `RequiresPin`. There is no need to change the handler.

The type constraints of a behavior decide which requests it applies to: the container skips it, without an error, for the others. `DependencyInjectionTests` checks the behaviors of every request, so update it when adding one.

## Aggregation and partial failure

`GetPhysicalHomeHandler` queries four sources at the same time. Loans, limit, and fines are required: if one fails, the operation fails. Holds are optional: if they fail, the screen is shown without them, the response reports `"unavailableSections": ["holds"]`, and a warning is logged.

Deciding which data is optional is a product decision. Silently omitting a fine, for example, would mislead the member.

## Time

Handlers receive `TimeProvider`, and domain rules receive the date as a parameter. This way, the tests control the calendar.

The current date decides whether a loan is overdue and how much the fine is. It comes from the time zone in `Library:TimeZone`, never from the server, which usually runs in UTC. To get it, use `GetToday()`.
