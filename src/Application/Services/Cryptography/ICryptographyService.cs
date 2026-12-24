namespace Application.Services.Cryptography;

/// <summary>
/// Provides cryptographic operations used by use cases.
/// </summary>
public interface ICryptographyService
{
    /// <summary>
    /// Generates a stable pseudonym for an identifier without revealing the original value.
    /// </summary>
    /// <param name="value">Original identifier.</param>
    /// <returns>The pseudonym in hexadecimal.</returns>
    string Pseudonymize(string value);
}
