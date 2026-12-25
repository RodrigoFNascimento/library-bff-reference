namespace Application.Messaging;

/// <summary>
/// Marks the input of a use case, delivered to its handler by <see cref="ISender"/>.
/// </summary>
/// <typeparam name="TResponse">Type returned by the use case.</typeparam>
public interface IRequest<TResponse>;
