namespace Application.RequestPolicies;

/// <summary>
/// Indicates that the use case can only run after PIN validation.
/// </summary>
/// <param name="MemberId">Authenticated member identifier.</param>
/// <param name="Pin">PIN of the member's primary card.</param>
public abstract record RequiresPin(string MemberId, string Pin);
