using Application.Reasons.Security;
using Application.Repositories;
using FluentResults;
using Infrastructure.ExternalApis;
using System.Net;
using System.Net.Http.Json;

namespace Infrastructure.Repositories.Pins;

/// <summary>
/// Accesses the API that validates the card PINs.
/// </summary>
internal sealed class PinApiRepository : DownstreamApiRepository, IPinRepository
{
    public PinApiRepository(HttpClient httpClient)
        : base(httpClient, "PIN API")
    {
    }

    public async Task<Result> AuthenticateAsync(
        string cardNumber,
        string pin,
        CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "authentication")
        {
            Content = JsonContent.Create(new { cardNumber, pin })
        };

        return await SendAsync(
            request,
            cancellationToken,
            static statusCode => statusCode switch
            {
                HttpStatusCode.UnprocessableEntity => new SecurityError(
                    "Invalid PIN.",
                    SecurityFailures.InvalidPin),
                HttpStatusCode.Locked => new SecurityError(
                    "Too many invalid attempts. Try again later.",
                    SecurityFailures.AuthenticationTemporarilyBlocked),
                _ => null
            });
    }
}
