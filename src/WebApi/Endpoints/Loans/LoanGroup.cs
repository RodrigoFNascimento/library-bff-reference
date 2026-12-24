using Asp.Versioning;
using WebApi.Endpoints.Loans.V1.ConfirmCheckout;
using WebApi.Endpoints.Loans.V1.CreateCheckout;
using WebApi.Endpoints.Loans.V1.GetCheckout;
using WebApi.Endpoints.Loans.V1.RenewLoan;
using WebApi.Extensions;

namespace WebApi.Endpoints.Loans;

/// <summary>
/// Groups the physical loan endpoints.
/// </summary>
internal static class LoanGroup
{
    /// <summary>
    /// Adds the loan endpoints.
    /// </summary>
    /// <param name="app">Application route builder.</param>
    /// <returns>The route builder, for chaining.</returns>
    public static IEndpointRouteBuilder MapLoanEndpoints(this IEndpointRouteBuilder app)
    {
        var apiVersionSet = app.NewApiVersionSet("Loans")
            .HasApiVersion(new ApiVersion(1, 0))
            .Build();

        var group = app.MapGroup("v{version:apiVersion}/loans")
            .WithApiVersionSet(apiVersionSet)
            .WithTags("Loans")
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .RequireAuthorization()
            .RequireClientVersionValidation();

        var v1Group = group.MapToApiVersion(1, 0);
        new CreateCheckoutEndpoint().MapEndpoint(v1Group);
        new GetCheckoutEndpoint().MapEndpoint(v1Group);
        new ConfirmCheckoutEndpoint().MapEndpoint(v1Group);
        new RenewLoanEndpoint().MapEndpoint(v1Group);

        return app;
    }
}
