using Application.Constants;
using Application.Providers;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Infrastructure.Providers;

internal sealed class HttpContextProvider : IHttpContextProvider
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public HttpContextProvider(IHttpContextAccessor httpContextAccessor) =>
        _httpContextAccessor = httpContextAccessor;

    public string GetClientAttestation() => GetHeader(HttpHeaderNames.ClientAttestation);

    public string GetClientPlatform() => GetHeader(HttpHeaderNames.ClientPlatform);

    public string GetClientVersion() => GetHeader(HttpHeaderNames.ClientVersion);

    public ClaimsPrincipal? GetUser() => _httpContextAccessor.HttpContext?.User;

    // The ASP.NET Core header collection is case-insensitive.
    private string GetHeader(string name) =>
        _httpContextAccessor.HttpContext?.Request.Headers[name].ToString() ?? string.Empty;
}
