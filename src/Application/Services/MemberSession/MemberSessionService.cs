using Application.Providers;

namespace Application.Services.MemberSession;

internal sealed class MemberSessionService : IMemberSessionService
{
    private readonly IHttpContextProvider _httpContextProvider;

    public MemberSessionService(IHttpContextProvider httpContextProvider) =>
        _httpContextProvider = httpContextProvider;

    public bool IsAuthenticated() =>
        _httpContextProvider.GetUser()?.Identity?.IsAuthenticated ?? false;

    public string? GetMemberId() =>
        _httpContextProvider.GetUser()?.FindFirst("sub")?.Value;

    public string? GetSessionId() =>
        _httpContextProvider.GetUser()?.FindFirst("sid")?.Value;
}
