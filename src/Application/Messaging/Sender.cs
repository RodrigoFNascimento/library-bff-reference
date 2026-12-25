using System.Collections.Concurrent;

namespace Application.Messaging;

internal sealed class Sender : ISender
{
    // Building the generic type uses reflection, so it is done only once per request type.
    private static readonly ConcurrentDictionary<Type, object> _pipelines = new();

    private readonly IServiceProvider _serviceProvider;

    public Sender(IServiceProvider serviceProvider) => _serviceProvider = serviceProvider;

    public Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken)
    {
        var pipeline = (RequestPipeline<TResponse>)_pipelines.GetOrAdd(
            request.GetType(),
            static requestType => Activator.CreateInstance(
                typeof(RequestPipeline<,>).MakeGenericType(requestType, typeof(TResponse)))!);

        return pipeline.Run(request, _serviceProvider, cancellationToken);
    }
}
