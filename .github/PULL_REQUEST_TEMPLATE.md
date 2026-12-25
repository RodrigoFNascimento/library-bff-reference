<!--
Fill in the sections below the comments. The comments do not appear in the published pull request.
Remove the optional sections that do not apply.
-->

## Reason

<!--
Explain why the change is necessary and what the impact is for users or developers.

Example:

The generic error does not tell the member what to do and leads to new attempts that will never succeed.
-->

## Current behavior

<!--
Optional when the application behavior does not change.

Describe how the application behaves on the target branch, before the changes.
Prefer Gherkin syntax (Given, When, Then), with verbs in the present tense and third person singular.

Example:

```gherkin
Scenario: Renewal of an overdue loan

Given the member has an overdue loan
When the member requests the renewal
Then the API responds with the generic error "An unexpected internal error occurred."
And the due date is not changed
```
-->

## New behavior

<!--
Optional when the application behavior does not change.

Describe how the application behaves on the source branch.
Highlight changed business rules, flows, and contracts.
If the HTTP contract changes, state whether published versions of the app keep working.

Example:

```gherkin
Scenario: Renewal of an overdue loan with a clear message

Given the member has an overdue loan
When the member requests the renewal
Then the API responds with status 422
And reports "The loan is overdue. Return the book at a branch."
And the due date is not changed
```
-->

## Technical description

<!--
Summarize the code changes: components, contracts, dependencies, settings, and architecture decisions.

Example:

- Added `Loan.GetRenewalRefusal`, which identifies the reason for the refusal.
- Changed `RenewLoanHandler` to return `BusinessError` before calling the circulation API.
- Documented status 422 in `POST /v1/loans/{loanId}/renewal`.
-->

## Related task

<!--
Optional when there is no task.

Provide the link or reference. On GitHub, "Closes" closes the issue after the merge.

Example: Closes #42
-->

## Tests

<!--
Optional when there are no applicable tests.

List the tests performed, the commands, and the results. Include evidence when it helps the review, without sensitive data.

Example:

- [x] **Unit:** `LoanTests` and `RenewLoanHandlerTests` cover on-time, overdue, and reserved loans.
- [x] **Integration:** `EndpointsTests` covers the status 422 of an overdue loan.
- [x] **Complete solution:** `dotnet test LibraryBff.slnx`, with no failures.
- [x] **Manual:** "Renew a loan" request from `requests.http`, with loan `loan-2`.
-->

## Notes

<!--
Optional when there are no notes.

Report anything that affects the review or the deployment: environment variables, feature flags, execution order, risks, and limitations.

Example:

- **Configuration:** set `Jwt__SigningCertificate__FilePath` in the environment before deploying.
- **Feature flag:** keep `PinValidation` enabled. Disabling it skips the PIN check.
-->
