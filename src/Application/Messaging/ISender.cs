namespace Application.Messaging;

/// <summary>
/// Delivers requests to their use cases.
/// </summary>
public interface ISender
{
    /// <summary>
    /// Runs the behaviors and the handler of a request.
    /// </summary>
    /// <typeparam name="TResponse">Response type.</typeparam>
    /// <param name="request">Input of the use case.</param>
    /// <param name="cancellationToken">Token that cancels the operation.</param>
    /// <returns>The response of the use case.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when the request has no registered handler.
    /// </exception>
    Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken);
}
