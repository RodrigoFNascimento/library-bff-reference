using Application.Models.Client;
using Application.Providers;
using Application.Reasons;
using Application.Services.ClientVersion;
using FluentResults;
using Microsoft.AspNetCore.Http;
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

    private async Task InvokeAsync(ClientVersionValidationFilter filter) =>
        await filter.InvokeAsync(
            new DefaultEndpointFilterInvocationContext(HttpResults.CreateContext()),
            _ =>
            {
                _wasNextCalled = true;
                return ValueTask.FromResult<object?>(null);
            });
}
