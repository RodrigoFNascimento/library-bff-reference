using Microsoft.Extensions.DependencyInjection;

namespace Application.Messaging;

/// <summary>
/// Runs a request when only its response type is known at compile time.
/// </summary>
/// <typeparam name="TResponse">Response type.</typeparam>
internal abstract class RequestPipeline<TResponse>
{
    /// <summary>
    /// Runs the behaviors, in registration order, and then the handler.
    /// </summary>
    /// <param name="request">Input of the use case.</param>
    /// <param name="serviceProvider">Provider of the handler and the behaviors.</param>
    /// <param name="cancellationToken">Token that cancels the operation.</param>
    /// <returns>The response of the use case.</returns>
    public abstract Task<TResponse> Run(
        IRequest<TResponse> request,
        IServiceProvider serviceProvider,
        CancellationToken cancellationToken);
}

/// <summary>
/// Resolves and runs the handler and the behaviors of a request type.
/// </summary>
/// <typeparam name="TRequest">Request type.</typeparam>
/// <typeparam name="TResponse">Response type.</typeparam>
internal sealed class RequestPipeline<TRequest, TResponse> : RequestPipeline<TResponse>
    where TRequest : IRequest<TResponse>
{
    public override Task<TResponse> Run(
        IRequest<TResponse> request,
        IServiceProvider serviceProvider,
        CancellationToken cancellationToken)
    {
        var typedRequest = (TRequest)request;
        var handler = serviceProvider.GetRequiredService<IRequestHandler<TRequest, TResponse>>();
        var behaviors = serviceProvider.GetServices<IPipelineBehavior<TRequest, TResponse>>();

        RequestHandlerDelegate<TResponse> pipeline = token => handler.Handle(typedRequest, token);

        // Wraps from the inside out, so that the first registered behavior is the outermost one.
        foreach (var behavior in behaviors.Reverse())
        {
            var next = pipeline;
            pipeline = token => behavior.Handle(typedRequest, next, token);
        }

        return pipeline(cancellationToken);
    }
}
