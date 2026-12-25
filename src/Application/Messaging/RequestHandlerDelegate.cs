namespace Application.Messaging;

/// <summary>
/// Runs the remaining behaviors and the handler of a request.
/// </summary>
/// <typeparam name="TResponse">Response type.</typeparam>
/// <param name="cancellationToken">Token that cancels the operation.</param>
/// <returns>The response of the use case.</returns>
internal delegate Task<TResponse> RequestHandlerDelegate<TResponse>(CancellationToken cancellationToken);
