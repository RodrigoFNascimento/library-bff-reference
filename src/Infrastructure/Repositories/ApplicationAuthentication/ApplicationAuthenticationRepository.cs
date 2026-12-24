using Application.Repositories;
using FluentResults;
using Infrastructure.ExternalApis;
using Infrastructure.Settings;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Options;

namespace Infrastructure.Repositories.ApplicationAuthentication;

/// <summary>
/// Gets tokens from the identity API and reuses them while they are valid.
/// </summary>
internal sealed class ApplicationAuthenticationRepository
    : DownstreamApiRepository, IApplicationAuthenticationRepository
{
    private const string CacheKey = "application-token";
    private const int ExpirationMarginSeconds = 10;
    private readonly IDistributedCache _cache;
    private readonly IOptionsMonitor<ApplicationCredentials> _credentials;

    public ApplicationAuthenticationRepository(
        HttpClient httpClient,
        IDistributedCache cache,
        IOptionsMonitor<ApplicationCredentials> credentials)
        : base(httpClient, "Identity API")
    {
        _cache = cache;
        _credentials = credentials;
    }

    public async Task<Result<string>> AuthenticateAsync(bool bypassCache, CancellationToken cancellationToken)
    {
        if (!bypassCache)
        {
            var cachedToken = await _cache.GetStringAsync(CacheKey, cancellationToken);

            if (!string.IsNullOrWhiteSpace(cachedToken))
                return cachedToken;
        }

        var credentials = _credentials.CurrentValue;

        using var request = new HttpRequestMessage(HttpMethod.Post, "oauth/token")
        {
            Content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["grant_type"] = "client_credentials",
                ["client_id"] = credentials.Username,
                ["client_secret"] = credentials.Password
            })
        };

        var sendResult = await SendAsync<TokenApiResponse>(request, cancellationToken);

        if (sendResult.IsFailed)
            return sendResult.ToResult();

        var token = sendResult.Value;
        var lifetimeSeconds = token.ExpiresIn - ExpirationMarginSeconds;

        // Tokens that are too short-lived are used once, without caching.
        if (lifetimeSeconds > 0)
        {
            await _cache.SetStringAsync(
                CacheKey,
                token.AccessToken,
                new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(lifetimeSeconds)
                },
                cancellationToken);
        }

        return token.AccessToken;
    }
}
