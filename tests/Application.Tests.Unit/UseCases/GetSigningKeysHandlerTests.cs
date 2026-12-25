using Application.Models.Identity;
using Application.Services.SigningKeys;
using Application.UseCases.Discovery.GetSigningKeys;
using FluentResults;
using NSubstitute;

namespace Application.Tests.Unit.UseCases;

public sealed class GetSigningKeysHandlerTests
{
    private readonly IPublicSigningKeyProvider _provider = Substitute.For<IPublicSigningKeyProvider>();

    [Fact]
    public async Task Handle_WhenKeyIsAvailable_ShouldReturnIt()
    {
        // Arrange
        var key = new PublicSigningKey("key-1", "RS256", "modulus", "exponent");
        _provider
            .GetPublicKeys()
            .Returns(Result.Ok<IReadOnlyList<PublicSigningKey>>([key]));

        // Act
        var result = await HandleAsync();

        // Assert
        Assert.Same(key, Assert.Single(result.Value.Keys));
    }

    [Fact]
    public async Task Handle_WhenCertificateCannotBeUsed_ShouldReturnFailure()
    {
        // Arrange
        _provider
            .GetPublicKeys()
            .Returns(new Error("certificate"));

        // Act
        var result = await HandleAsync();

        // Assert
        Assert.True(result.IsFailed);
    }

    private Task<Result<GetSigningKeysResponse>> HandleAsync() =>
        new GetSigningKeysHandler(_provider).Handle(
            new GetSigningKeysRequest(),
            TestContext.Current.CancellationToken);
}
