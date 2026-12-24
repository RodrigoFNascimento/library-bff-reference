using Application.Repositories;
using Application.Services.LibraryCards;
using Application.Services.PinValidation;
using FluentResults;
using Microsoft.FeatureManagement;

namespace Infrastructure.Services;

internal sealed class PinValidationService : IPinValidationService
{
    private readonly IFeatureManager _featureManager;
    private readonly ILibraryCardService _libraryCardService;
    private readonly IPinRepository _pinRepository;

    public PinValidationService(
        IFeatureManager featureManager,
        ILibraryCardService libraryCardService,
        IPinRepository pinRepository)
    {
        _featureManager = featureManager;
        _libraryCardService = libraryCardService;
        _pinRepository = pinRepository;
    }

    public async Task<Result> ValidateAsync(string memberId, string pin, CancellationToken cancellationToken)
    {
        if (!await _featureManager.IsEnabledAsync(FeatureFlags.PinValidation, cancellationToken))
            return Result.Ok();

        var getPrimaryCardResult = await _libraryCardService.GetPrimaryCardAsync(memberId, cancellationToken);

        return getPrimaryCardResult.IsFailed
            ? getPrimaryCardResult.ToResult()
            : await _pinRepository.AuthenticateAsync(getPrimaryCardResult.Value.Number, pin, cancellationToken);
    }
}
