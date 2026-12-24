namespace WebApi.Endpoints.Loans.V1.RenewLoan;

/// <summary>
/// Exposes the renewal of a loan.
/// </summary>
internal sealed class RenewLoanEndpoint : IEndpointDefinition
{
    public IEndpointRouteBuilder MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/{loanId}/renewal", RenewLoanHandler.Handle)
            .WithName("RenewLoan")
            .WithSummary("Renews a loan.")
            .WithDescription("Extends the due date when the loan is not overdue, on hold, or at the renewal limit. "
                + "Repeating the request with the same due date does not renew the loan again.")
            .Produces<RenewLoanResponse>()
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status422UnprocessableEntity)
            .ProducesProblem(StatusCodes.Status429TooManyRequests);

        return app;
    }
}
