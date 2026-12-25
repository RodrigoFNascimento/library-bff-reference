---
paths:
  - "tests/**/*.cs"
---

# C# tests

- Before creating or changing tests, examine nearby tests for the same layer or behavior to identify the existing patterns for setup, construction of the object under test, and organization.
- Follow the conventions in [`docs/testing.md`](../../docs/testing.md), including the Arrange/Act/Assert markers.
- Name tests in English, in the format `Subject_WhenCondition_ShouldResult`. `Subject` is the operation, rule, or component under test, in domain terms. It can match the method name when that is the clearest term (for example, `GetRenewedDueDate`), but it does not have to; omit technical details such as the `Async` suffix, and prefer the operation to `Handle` in handler tests (for example, `RenewLoan`). Apply this to new tests and to tests you are already changing; do not rename the others just to follow it.
- Use `TestContext.Current.CancellationToken` in calls that accept cancellation.
- In NSubstitute setups, always put the chained `.Returns(...)` call on the line after the configured call.
- In tests, name the numeric arguments of `DateTime` and `DateOnly`, such as `year`, `month`, `day`, `hour`, `minute`, and `second`, to make the meaning of the values explicit; for `DateTime`, also provide the appropriate `DateTimeKind`.
- Before finishing, check the step markers present in each test you created or changed; do not include `// Arrange` when there is no setup in the test body.
