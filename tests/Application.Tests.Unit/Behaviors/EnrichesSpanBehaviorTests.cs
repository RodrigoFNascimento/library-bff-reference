using Application.Behaviors;
using Application.Reasons;
using Application.Services.SpanEnricher;
using Application.UseCases.Branches.GetOpeningHours;
using FluentResults;
using NSubstitute;

namespace Application.Tests.Unit.Behaviors;

public sealed class EnrichesSpanBehaviorTests
{
    private readonly ISpanEnricher _spanEnricher = Substitute.For<ISpanEnricher>();

    [Fact]
    public async Task Handle_WhenFailureIsExpected_ShouldSetSuccessStatus()
    {
        // Act
        await HandleAsync(new BusinessError());

        // Assert
        _spanEnricher.Received(1).SetSuccessStatus();
        _spanEnricher.DidNotReceiveWithAnyArgs().SetErrorStatus(default!);
    }

    [Fact]
    public async Task Handle_WhenFailureIsUnexpected_ShouldSetErrorStatus()
    {
        // Act
        await HandleAsync(new Error("failure"));

        // Assert
        _spanEnricher.Received(1).SetErrorStatus("failure");
        _spanEnricher.DidNotReceive().SetSuccessStatus();
    }

    private Task<Result<GetOpeningHoursResponse>> HandleAsync(Error error) =>
        new EnrichesSpanBehavior<GetOpeningHoursRequest, Result<GetOpeningHoursResponse>>(_spanEnricher).Handle(
            new GetOpeningHoursRequest("downtown"),
            _ => Task.FromResult(Result.Fail<GetOpeningHoursResponse>(error)),
            TestContext.Current.CancellationToken);
}
