using Application.Messaging;
using Microsoft.Extensions.DependencyInjection;

namespace Application.Tests.Unit.Messaging;

public sealed class SenderTests
{
    private readonly List<string> _steps = [];

    [Fact]
    public async Task Send_WhenBehaviorsAreRegistered_ShouldRunThemInOrderAroundTheHandler()
    {
        // Arrange
        await using var provider = CreateProvider(
            new RecordingBehavior("outer", _steps),
            new RecordingBehavior("inner", _steps));

        // Act
        var response = await new Sender(provider).Send(
            new EchoRequest("hello"),
            TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal("hello", response);
        Assert.Equal(["outer:before", "inner:before", "handler", "inner:after", "outer:after"], _steps);
    }

    [Fact]
    public async Task Send_WhenBehaviorDoesNotContinue_ShouldNotRunTheHandler()
    {
        // Arrange
        await using var provider = CreateProvider(new BlockingBehavior());

        // Act
        var response = await new Sender(provider).Send(
            new EchoRequest("hello"),
            TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal("blocked", response);
        Assert.Empty(_steps);
    }

    [Fact]
    public async Task Send_WhenCancellationIsRequested_ShouldPassTheTokenToTheHandler()
    {
        // Arrange
        await using var provider = CreateProvider(new RecordingBehavior("behavior", _steps));
        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync();

        // Act
        Task<string> Send() => new Sender(provider).Send(new EchoRequest("hello"), cancellation.Token);

        // Assert
        await Assert.ThrowsAsync<OperationCanceledException>(Send);
        Assert.Equal(["behavior:before"], _steps);
    }

    [Fact]
    public async Task Send_WhenRequestHasNoHandler_ShouldThrow()
    {
        // Arrange
        await using var provider = new ServiceCollection().BuildServiceProvider();

        // Act
        Task<string> Send() => new Sender(provider).Send(
            new EchoRequest("hello"),
            TestContext.Current.CancellationToken);

        // Assert
        await Assert.ThrowsAsync<InvalidOperationException>(Send);
    }

    private ServiceProvider CreateProvider(params IPipelineBehavior<EchoRequest, string>[] behaviors)
    {
        var services = new ServiceCollection()
            .AddSingleton<IRequestHandler<EchoRequest, string>>(new EchoHandler(_steps));

        foreach (var behavior in behaviors)
            services.AddSingleton(behavior);

        return services.BuildServiceProvider();
    }

    private sealed record EchoRequest(string Text) : IRequest<string>;

    private sealed class EchoHandler : IRequestHandler<EchoRequest, string>
    {
        private readonly List<string> _steps;

        public EchoHandler(List<string> steps) => _steps = steps;

        public Task<string> Handle(EchoRequest request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            _steps.Add("handler");
            return Task.FromResult(request.Text);
        }
    }

    private sealed class RecordingBehavior : IPipelineBehavior<EchoRequest, string>
    {
        private readonly string _name;
        private readonly List<string> _steps;

        public RecordingBehavior(string name, List<string> steps)
        {
            _name = name;
            _steps = steps;
        }

        public async Task<string> Handle(
            EchoRequest request,
            RequestHandlerDelegate<string> next,
            CancellationToken cancellationToken)
        {
            _steps.Add($"{_name}:before");
            var response = await next(cancellationToken);
            _steps.Add($"{_name}:after");
            return response;
        }
    }

    private sealed class BlockingBehavior : IPipelineBehavior<EchoRequest, string>
    {
        public Task<string> Handle(
            EchoRequest request,
            RequestHandlerDelegate<string> next,
            CancellationToken cancellationToken) =>
            Task.FromResult("blocked");
    }
}
