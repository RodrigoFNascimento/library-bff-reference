namespace Application.Reasons.Security;

/// <summary>
/// Identifies which security check failed.
/// </summary>
/// <param name="Value">Stable code value, exposed in the HTTP contract.</param>
public readonly record struct SecurityFailureCode(string Value)
{
    public override string ToString() => Value;
}
