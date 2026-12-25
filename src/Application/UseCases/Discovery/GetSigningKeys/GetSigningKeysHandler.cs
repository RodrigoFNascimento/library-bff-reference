using Application.Services.SigningKeys;
using FluentResults;
using MediatR;

namespace Application.UseCases.Discovery.GetSigningKeys;

internal sealed class GetSigningKeysHandler
    : IRequestHandler<GetSigningKeysRequest, Result<GetSigningKeysResponse>>
{
    private readonly IPublicSigningKeyProvider _publicSigningKeyProvider;

    public GetSigningKeysHandler(IPublicSigningKeyProvider publicSigningKeyProvider) =>
        _publicSigningKeyProvider = publicSigningKeyProvider;

    public Task<Result<GetSigningKeysResponse>> Handle(
        GetSigningKeysRequest request,
        CancellationToken cancellationToken) =>
        Task.FromResult(_publicSigningKeyProvider.GetPublicKeys().Map(keys => new GetSigningKeysResponse(keys)));
}
