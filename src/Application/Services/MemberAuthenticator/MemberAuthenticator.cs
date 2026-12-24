using Application.Models.Client;
using Application.Models.Identity;
using Application.Providers;
using Application.Reasons.Security;
using Application.Repositories;
using Application.Services.SpanEnricher;
using FluentResults;

namespace Application.Services.MemberAuthenticator;

internal sealed class MemberAuthenticator : IMemberAuthenticator
{
    private readonly IHttpContextProvider _httpContextProvider;
    private readonly IIdentityRepository _identityRepository;
    private readonly ISpanEnricher _spanEnricher;

    public MemberAuthenticator(
        IHttpContextProvider httpContextProvider,
        IIdentityRepository identityRepository,
        ISpanEnricher spanEnricher)
    {
        _httpContextProvider = httpContextProvider;
        _identityRepository = identityRepository;
        _spanEnricher = spanEnricher;
    }

    public async Task<Result<AuthenticatedSession>> AuthenticateAsync(
        string username,
        string password,
        CancellationToken cancellationToken)
    {
        var clientPlatform = _httpContextProvider.GetClientPlatform();

        if (!Enum.TryParse<OperatingSystemFamily>(clientPlatform, ignoreCase: true, out var osFamily)
            || !Enum.IsDefined(osFamily))
        {
            return new SecurityError("Invalid username or password.", SecurityFailures.InvalidCredentials)
                .CausedBy("Invalid platform.");
        }

        var authenticateMemberResult = await _identityRepository.AuthenticateMemberAsync(
            username,
            password,
            osFamily,
            cancellationToken);

        // Value throws on failed results; ValueOrDefault does not.
        _spanEnricher.AddAuthenticationEvent(
            authenticateMemberResult.ValueOrDefault?.Member.MemberId,
            authenticateMemberResult.IsSuccess);

        return authenticateMemberResult;
    }
}
