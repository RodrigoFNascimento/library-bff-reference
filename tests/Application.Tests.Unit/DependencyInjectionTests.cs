using Application.Behaviors;
using Application.Messaging;
using Application.Reasons.Security;
using Application.Repositories;
using Application.RequestPolicies;
using Application.Services.PinValidation;
using Application.Services.SpanEnricher;
using Application.UseCases.Checkouts.ConfirmCheckout;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;

namespace Application.Tests.Unit;

public sealed class DependencyInjectionTests
{
    private readonly IPinValidationService _pinValidationService = Substitute.For<IPinValidationService>();
    private readonly ICirculationRepository _circulationRepository = Substitute.For<ICirculationRepository>();

    public static TheoryData<Type> RequestTypes =>
        [.. typeof(DependencyInjection).Assembly.GetTypes().Where(type => FindRequestContract(type) is not null)];

    [Theory]
    [MemberData(nameof(RequestTypes))]
    public void Requests_WhenApplicationIsRegistered_ShouldHaveExactlyOneHandler(Type requestType)
    {
        // Arrange
        var handlerType = MakeGenericType(typeof(IRequestHandler<,>), requestType);

        // Act
        var services = new ServiceCollection().AddApplication();

        // Assert
        Assert.Single(services, service => service.ServiceType == handlerType);
    }

    [Theory]
    [MemberData(nameof(RequestTypes))]
    public async Task Behaviors_WhenApplicationIsRegistered_ShouldApplyInOrder(Type requestType)
    {
        // Arrange
        await using var provider = CreateProvider();
        Type[] expectedBehaviors = requestType.IsAssignableTo(typeof(RequiresPin))
            ? [typeof(EnrichesSpanBehavior<,>), typeof(LoggingBehavior<,>), typeof(RequiresPinBehavior<,>)]
            : [typeof(EnrichesSpanBehavior<,>), typeof(LoggingBehavior<,>)];

        // Act
        var behaviors = provider.GetServices(MakeGenericType(typeof(IPipelineBehavior<,>), requestType));

        // Assert
        Assert.Equal(expectedBehaviors, behaviors.Select(behavior => behavior!.GetType().GetGenericTypeDefinition()));
    }

    [Fact]
    public async Task Send_WhenPinIsInvalid_ShouldNotRunTheUseCase()
    {
        // Arrange
        _pinValidationService
            .ValidateAsync(TestData.MemberId, "1234", Arg.Any<CancellationToken>())
            .Returns(new SecurityError("Invalid PIN.", SecurityFailures.InvalidPin));
        await using var provider = CreateProvider();

        // Act
        var confirmCheckoutResult = await provider.GetRequiredService<ISender>().Send(
            new ConfirmCheckoutRequest(TestData.MemberId, "checkout-1", "1234"),
            TestContext.Current.CancellationToken);

        // Assert
        Assert.IsType<SecurityError>(Assert.Single(confirmCheckoutResult.Errors));
        Assert.Empty(_circulationRepository.ReceivedCalls());
    }

    private ServiceProvider CreateProvider() =>
        new ServiceCollection()
            .AddApplication()
            .AddSingleton(typeof(ILogger<>), typeof(NullLogger<>))
            .AddSingleton(Substitute.For<ISpanEnricher>())
            .AddSingleton(_pinValidationService)
            .AddSingleton(_circulationRepository)
            .BuildServiceProvider();

    private static Type MakeGenericType(Type definition, Type requestType) =>
        definition.MakeGenericType(requestType, FindRequestContract(requestType)!.GenericTypeArguments[0]);

    private static Type? FindRequestContract(Type type) =>
        Array.Find(
            type.GetInterfaces(),
            contract => contract.IsGenericType && contract.GetGenericTypeDefinition() == typeof(IRequest<>));
}
