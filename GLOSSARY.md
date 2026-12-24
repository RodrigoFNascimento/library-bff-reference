# Glossary

| Term | In code | Meaning |
| --- | --- | --- |
| Member | `Member` | Person registered with the library; the end user of the app |
| Card | `LibraryCard` | Identifies the member; the primary card is the first one that is active, valid, and belongs to the account holder |
| Dependent | `IsDependent` | Holder of a card linked to another member |
| Loan | `Loan`, `DigitalLoan` | Physical or digital book in the member's possession |
| Limit | `LoanLimit` | Number of simultaneous loans |
| Fine | `Fine` | Amount charged for a late return |
| PIN | `Pin` | Four-digit code that confirms sensitive operations |
| Renewal | `RenewLoan` | Extension of the due date |
| Hold | `Hold` | Place in the queue for a borrowed book |
| Checkout | `Checkout` | Request to borrow a physical book; it is approved, denied, or waits for the PIN |
| Branch | `Branch` | Physical location of the library |
| Collection | `Home.Physical`, `Home.Digital` | Physical books or digital books, each with its own home screen |
| Downstream API | `ExternalApi` | Internal API consumed by the BFF |
| Application | `ApplicationCredentials` | The BFF itself, when it authenticates with a downstream API |
| App attestation | `AppAttestation` | Proof, signed by an external provider, that a request comes from the genuine app |
| Session | `AuthenticatedSession` | Period between the login and the logout, in which the app renews its access without asking for the password |
| Refresh token | `RefreshToken` | Single-use token that renews the session |
