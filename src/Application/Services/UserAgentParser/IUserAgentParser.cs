namespace Application.Services.UserAgentParser;

/// <summary>
/// Extracts information from the app User-Agent.
/// </summary>
public interface IUserAgentParser
{
    /// <summary>
    /// Interprets a known User-Agent.
    /// </summary>
    /// <param name="userAgent">User-Agent header value.</param>
    /// <returns>The extracted data, or <see langword="null"/> when the format is unknown.</returns>
    UserAgentInfo? Parse(string? userAgent);
}
