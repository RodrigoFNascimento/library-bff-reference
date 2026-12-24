using Application.Services.SpanEnricher;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using WebApi.Handlers;

namespace WebApi.Tests.Unit.Handlers;

public sealed class GlobalExceptionHandlerTests
{
    [Fact]
    public async Task TryHandleAsync_WhenExceptionIsUnhandled_ShouldRespondWithoutDetails()
    {
        // Arrange
        var context = HttpResults.CreateContext();
        var exception = new InvalidOperationException("secret");
        var spanEnricher = Substitute.For<ISpanEnricher>();
        var sut = new GlobalExceptionHandler(
            NullLogger<GlobalExceptionHandler>.Instance,
            context.RequestServices.GetRequiredService<IProblemDetailsService>(),
            spanEnricher);

        // Act
        var wasHandled = await sut.TryHandleAsync(context, exception, TestContext.Current.CancellationToken);

        // Assert
        Assert.True(wasHandled);
        Assert.Equal(500, context.Response.StatusCode);
        Assert.DoesNotContain("secret", HttpResults.ReadBody(context).GetRawText());
        spanEnricher.Received(1).EnrichWithException(exception);
    }
}
