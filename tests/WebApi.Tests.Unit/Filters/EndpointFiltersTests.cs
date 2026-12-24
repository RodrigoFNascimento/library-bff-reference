using Application.Models.Client;
using Application.Providers;
using Application.Reasons;
using Application.Reasons.Security;
using Application.Services.AppAttestation;
using Application.Services.ClientVersion;
using FluentResults;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using WebApi.Filters.EndpointFilters;

namespace WebApi.Tests.Unit.Filters;

public sealed class EndpointFiltersTests
{
    private readonly IHttpContextProvider _httpContextProvider = Substitute.For<IHttpContextProvider>();
    private bool _wasNextCalled;

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ClientVersionFilter_WhenVersionIsChecked_ShouldContinueOnlyOnSuccess(bool isValid)
    {
        // Arrange
        var service = Substitute.For<IClientVersionService>();
        _httpContextProvider
            .GetClientPlatform()
            .Returns("iOS");
        _httpContextProvider
            .GetClientVersion()
            .Returns("1.2.3");
        service
            .CheckAsync("iOS", new SemanticVersion(1, 2, 3), Arg.Any<CancellationToken>())
            .Returns(Result.OkIf(isValid, new BusinessError()));

        // Act
        await InvokeAsync(new ClientVersionValidationFilter(
            service,
            _httpContextProvider,
            HttpResults.Mapper,
            NullLogger<ClientVersionValidationFilter>.Instance));

        // Assert
        Assert.Equal(isValid, _wasNextCalled);
    }

    [Theory]
    [InlineData(nameof(BusinessError), LogLevel.Warning)]
    [InlineData(nameof(ClientUpgradeRequiredError), LogLevel.Warning)]
    [InlineData(nameof(ValidationError), LogLevel.Warning)]
    [InlineData(nameof(Error), LogLevel.Error)]
    public async Task ClientVersionFilter_WhenVersionIsRejected_ShouldLogOnlyOutagesAsErrors(
        string errorType,
        LogLevel expectedLevel)
    {
        // Arrange
        var exception = new InvalidOperationException("cause");
        Error error = errorType switch
        {
            nameof(BusinessError) => new BusinessError(),
            nameof(ClientUpgradeRequiredError) => new ClientUpgradeRequiredError(new SemanticVersion(1, 0, 0)),
            nameof(ValidationError) => new ValidationError("header", "message"),
            _ => new Error("message")
        };
        var logger = Substitute.For<ILogger<ClientVersionValidationFilter>>();
        logger
            .IsEnabled(expectedLevel)
            .Returns(true);
        var service = Substitute.For<IClientVersionService>();
        service
            .CheckAsync(default!, default, TestContext.Current.CancellationToken)
            .ReturnsForAnyArgs(Result.Fail(error.CausedBy(exception)));

        // Act
        await InvokeAsync(new ClientVersionValidationFilter(
            service,
            _httpContextProvider,
            HttpResults.Mapper,
            logger));

        // Assert
        AssertLogged(logger, expectedLevel, exception);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task AppAttestationFilter_WhenTokenIsChecked_ShouldContinueOnlyOnSuccess(bool isValid)
    {
        // Arrange
        var service = CreateAttestationService(
            Result.OkIf(isValid, new SecurityError("message", SecurityFailures.InvalidAppAttestation)));

        // Act
        await InvokeAsync(new AppAttestationFilter(
            service,
            _httpContextProvider,
            HttpResults.Mapper,
            NullLogger<AppAttestationFilter>.Instance));

        // Assert
        Assert.Equal(isValid, _wasNextCalled);
    }

    [Theory]
    [InlineData(nameof(SecurityError), LogLevel.Warning)]
    [InlineData(nameof(ValidationError), LogLevel.Warning)]
    [InlineData(nameof(Error), LogLevel.Error)]
    public async Task AppAttestationFilter_WhenTokenIsRejected_ShouldLogOnlyOutagesAsErrors(
        string errorType,
        LogLevel expectedLevel)
    {
        // Arrange
        var exception = new InvalidOperationException("cause");
        Error error = errorType switch
        {
            nameof(SecurityError) => new SecurityError("message", SecurityFailures.InvalidAppAttestation),
            nameof(ValidationError) => new ValidationError("header", "message"),
            _ => new Error("message")
        };
        var logger = Substitute.For<ILogger<AppAttestationFilter>>();
        logger
            .IsEnabled(expectedLevel)
            .Returns(true);
        var service = CreateAttestationService(Result.Fail(error.CausedBy(exception)));

        // Act
        await InvokeAsync(new AppAttestationFilter(service, _httpContextProvider, HttpResults.Mapper, logger));

        // Assert
        AssertLogged(logger, expectedLevel, exception);
    }

    private static void AssertLogged(ILogger logger, LogLevel expectedLevel, Exception exception)
    {
        var arguments = Assert.Single(
            logger.ReceivedCalls(),
            call => call.GetMethodInfo().Name == nameof(ILogger.Log)).GetArguments();
        Assert.Equal(expectedLevel, arguments[0]);
        Assert.Same(exception, arguments[3]);
        Assert.Contains("Cause: cause", arguments[2]?.ToString());
    }

    private IAppAttestationService CreateAttestationService(Result result)
    {
        var service = Substitute.For<IAppAttestationService>();
        _httpContextProvider
            .GetClientAttestation()
            .Returns("token");
        service
            .ValidateAsync("token", Arg.Any<CancellationToken>())
            .Returns(result);

        return service;
    }

    private async Task InvokeAsync(IEndpointFilter filter) =>
        await filter.InvokeAsync(
            new DefaultEndpointFilterInvocationContext(HttpResults.CreateContext()),
            _ =>
            {
                _wasNextCalled = true;
                return ValueTask.FromResult<object?>(null);
            });
}
