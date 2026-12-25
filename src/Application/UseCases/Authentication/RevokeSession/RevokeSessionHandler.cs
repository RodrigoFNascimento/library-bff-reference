using Application.Messaging;
using Application.Repositories;
using FluentResults;

namespace Application.UseCases.Authentication.RevokeSession;

internal sealed class RevokeSessionHandler : IRequestHandler<RevokeSessionRequest, Result>
{
    private readonly IIdentityRepository _identityRepository;

    public RevokeSessionHandler(IIdentityRepository identityRepository) =>
        _identityRepository = identityRepository;

    public Task<Result> Handle(
        RevokeSessionRequest request,
        CancellationToken cancellationToken) =>
        _identityRepository.RevokeSessionAsync(request.RefreshToken, cancellationToken);
}
