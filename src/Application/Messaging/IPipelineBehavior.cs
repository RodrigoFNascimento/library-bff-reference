namespace Application.Messaging;

/// <summary>
/// Wraps the handlers to apply a policy common to many use cases.
/// </summary>
/// <remarks>
/// A behavior registered as an open generic applies only to the requests that satisfy its type constraints.
/// </remarks>
/// <typeparam name="TRequest">Request type.</typeparam>
/// <typeparam name="TResponse">Response type.</typeparam>
internal interface IPipelineBehavior<in TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    /// <summary>
    /// Applies the policy and decides whether the use case continues.
    /// </summary>
    /// <param name="request">Input of the use case.</param>
    /// <param name="next">Rest of the pipeline. Not calling it prevents the handler from running.</param>
    /// <param name="cancellationToken">Token that cancels the operation.</param>
    /// <returns>The response of the use case, or the one that replaces it.</returns>
    Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken);
}
