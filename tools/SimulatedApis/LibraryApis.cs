using Microsoft.AspNetCore.Mvc;

namespace SimulatedApis;

/// <summary>
/// Simulates the library business APIs.
/// </summary>
public static class LibraryApis
{
    /// <summary>
    /// Adds the member API.
    /// </summary>
    /// <param name="group">API group.</param>
    public static void MapMemberApi(this RouteGroupBuilder group) =>
        group.MapGet("/members/{id}/cards", (string id, LibraryData data) =>
            data.Members.FirstOrDefault(member => member.Id == id) is { } member
                ? Results.Ok(member.Cards.Select(card => new
                {
                    cardNumber = card.Number,
                    holderName = card.HolderName,
                    status = card.Status,
                    isDependent = card.IsDependent,
                    expiryDate = card.ExpiresOn
                }))
                : Results.NotFound());

    /// <summary>
    /// Adds the circulation API.
    /// </summary>
    /// <param name="group">API group.</param>
    public static void MapCirculationApi(this RouteGroupBuilder group)
    {
        group.MapGet("/members/{id}/loans", (string id, LibraryData data) =>
            data.Loans.Values.Where(loan => loan.MemberId == id).Select(loan => new
            {
                loanId = loan.Id,
                title = loan.Title,
                author = loan.Author,
                dueDate = loan.DueDate,
                renewalCount = loan.RenewalCount,
                isReserved = loan.IsReserved
            }));

        group.MapGet("/members/{id}/holds", (string id) =>
            id == "1001"
                ? new object[]
                {
                    new
                    {
                        holdId = "hold-1",
                        title = "Treasure Island",
                        queuePosition = 0,
                        pickupDeadline = LibraryData.Today.AddDays(3)
                    },
                    new { holdId = "hold-2", title = "Jane Eyre", queuePosition = 2 }
                }
                : []);

        group.MapGet("/members/{id}/limit", (string id, LibraryData data) => new
        {
            maximum = LibraryData.MaximumLoans,
            inUse = data.Loans.Values.Count(loan => loan.MemberId == id)
        });

        group.MapPut(
            "/members/{id}/loans/{loanId}/due-date",
            (string id, string loanId, RenewalRequest request, LibraryData data) =>
            {
                if (!data.Loans.TryGetValue(loanId, out var loan) || loan.MemberId != id)
                    return Results.NotFound();

                // Repeating the same due date does not count as another renewal, which keeps the PUT idempotent.
                if (loan.DueDate != request.DueDate)
                    data.Loans[loanId] = loan with
                    {
                        DueDate = request.DueDate,
                        RenewalCount = loan.RenewalCount + 1
                    };

                return Results.NoContent();
            });

        MapCheckouts(group);
    }

    /// <summary>
    /// Adds the digital collection API.
    /// </summary>
    /// <param name="group">API group.</param>
    public static void MapDigitalLibraryApi(this RouteGroupBuilder group)
    {
        group.MapGet("/members/{id}/loans", (string id) =>
        {
            var today = LibraryData.Today;

            return new[]
            {
                new { loanId = "digital-1", title = "Emma", author = "Jane Austen", expiryDate = today.AddDays(10), format = "EPUB" },
                new { loanId = "digital-2", title = "The Time Machine", author = "H. G. Wells", expiryDate = today.AddDays(-1), format = "PDF" }
            };
        });

        group.MapGet("/members/{id}/limit", (string id) => new { maximum = 3, inUse = 1 });
    }

    /// <summary>
    /// Adds the fines API.
    /// </summary>
    /// <param name="group">API group.</param>
    public static void MapFineApi(this RouteGroupBuilder group) =>
        group.MapGet("/members/{id}/fines", (string id) =>
            id == "1001"
                ? new object[] { new { fineId = "fine-1", reason = "Late return", amount = 4.50m } }
                : []);

    /// <summary>
    /// Adds the branch API.
    /// </summary>
    /// <param name="group">API group.</param>
    public static void MapBranchApi(this RouteGroupBuilder group) =>
        group.MapGet("/branches/{id}/opening-hours", (string id) =>
            id != "downtown"
                ? Results.NotFound()
                : Results.Ok(Enumerable.Range(0, 7).Select(day => day switch
                {
                    0 => (object)new { dayOfWeek = day },
                    6 => new { dayOfWeek = day, opensAt = new TimeOnly(9, 0), closesAt = new TimeOnly(13, 0) },
                    _ => new { dayOfWeek = day, opensAt = new TimeOnly(8, 0), closesAt = new TimeOnly(20, 0) }
                })));

    /// <summary>
    /// Adds the app management API.
    /// </summary>
    /// <param name="group">API group.</param>
    public static void MapAppManagementApi(this RouteGroupBuilder group) =>
        group.MapGet("/app-versions", () => new[]
        {
            new { platform = "iOS", minimumVersion = "2.0.0" },
            new { platform = "Android", minimumVersion = "2.1.0" }
        });

    /// <summary>
    /// Adds the PIN API.
    /// </summary>
    /// <param name="group">API group.</param>
    public static void MapPinApi(this RouteGroupBuilder group) =>
        group.MapPost("/authentication", (PinRequest request, LibraryData data, PinAttempts attempts) =>
        {
            var matches = data.Members.Any(member =>
                member.Pin == request.Pin
                && member.Cards.Any(card => card.Number == request.CardNumber));

            if (!attempts.TryRegister(request.CardNumber, matches))
                return Results.Problem("PIN blocked.", statusCode: StatusCodes.Status423Locked);

            return matches
                ? Results.NoContent()
                : Results.Problem("PIN does not match.", statusCode: StatusCodes.Status422UnprocessableEntity);
        });

    private static void MapCheckouts(RouteGroupBuilder group)
    {
        group.MapPost("/members/{id}/checkouts", (
            string id,
            CheckoutRequest request,
            [FromHeader(Name = "Idempotency-Key")] string idempotencyKey,
            LibraryData data) =>
        {
            if (!data.Books.TryGetValue(request.BookId, out var book))
                return Results.NotFound();

            // Simultaneous requests must neither repeat a checkout nor exceed the limit.
            lock (data.CheckoutsByIdempotencyKey)
            {
                // Each member has their own keys, so that no one receives the checkout of another member.
                if (data.CheckoutsByIdempotencyKey.TryGetValue((id, idempotencyKey), out var existingId))
                {
                    var existing = data.Checkouts[existingId];

                    return existing.BookId == request.BookId
                        ? Results.Ok(new { checkoutId = existingId, status = existing.Status })
                        : Results.Problem(
                            "The key was used for another book.",
                            statusCode: StatusCodes.Status422UnprocessableEntity);
                }

                if (data.Loans.Values.Count(loan => loan.MemberId == id) >= LibraryData.MaximumLoans)
                    return Results.Problem("Loan limit reached.", statusCode: StatusCodes.Status409Conflict);

                var checkoutId = Guid.NewGuid().ToString();
                data.CheckoutsByIdempotencyKey[(id, idempotencyKey)] = checkoutId;
                data.Checkouts[checkoutId] = new(id, request.BookId, book.CheckoutStatus);

                if (book.CheckoutStatus == "approved")
                    data.AddLoan(id, request.BookId);

                return Results.Ok(new { checkoutId, status = book.CheckoutStatus });
            }
        });

        group.MapGet("/members/{id}/checkouts/{checkoutId}", (string id, string checkoutId, LibraryData data) =>
            data.Checkouts.TryGetValue(checkoutId, out var checkout) && checkout.MemberId == id
                ? Results.Ok(new { checkoutId, status = checkout.Status })
                : Results.NotFound());

        group.MapPost("/members/{id}/checkouts/{checkoutId}/confirmation", (
            string id,
            string checkoutId,
            LibraryData data) =>
        {
            if (!data.Checkouts.TryGetValue(checkoutId, out var checkout) || checkout.MemberId != id)
                return Results.NotFound();

            var approved = checkout with { Status = "approved" };

            if (checkout.Status != "pending_pin" || !data.Checkouts.TryUpdate(checkoutId, approved, checkout))
                return Results.Conflict();

            data.AddLoan(id, checkout.BookId);
            return Results.NoContent();
        });
    }

    /// <summary>
    /// Contains the new due date of a loan.
    /// </summary>
    public sealed record RenewalRequest(DateOnly DueDate);

    /// <summary>
    /// Contains a card PIN.
    /// </summary>
    public sealed record PinRequest(string CardNumber, string Pin);

    /// <summary>
    /// Contains the data of a checkout.
    /// </summary>
    public sealed record CheckoutRequest(string BookId);
}
