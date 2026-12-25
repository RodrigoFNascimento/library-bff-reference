namespace Application.Messaging;

/// <summary>
/// Runs the use case of a request. Each request has exactly one handler.
/// </summary>
/// <typeparam name="TRequest">Request type.</typeparam>
/// <typeparam name="TResponse">Response type.</typeparam>
internal interface IRequestHandler<in TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    /// <summary>
    /// Runs the use case.
    /// </summary>
    /// <param name="request">Input of the use case.</param>
    /// <param name="cancellationToken">Token that cancels the operation.</param>
    /// <returns>The response of the use case.</returns>
    Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken);
}
