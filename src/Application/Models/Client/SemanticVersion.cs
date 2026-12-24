using System.Globalization;
using System.Text.RegularExpressions;

namespace Application.Models.Client;

/// <summary>
/// Stores the components of a <see href="https://semver.org/">semantic version</see>.
/// </summary>
/// <param name="Major">Major version.</param>
/// <param name="Minor">Minor version.</param>
/// <param name="Patch">Patch version.</param>
public sealed partial record SemanticVersion(int Major, int Minor, int Patch)
    : IComparable<SemanticVersion>
{
    /// <summary>
    /// Tries to convert the text representation of a semantic version.
    /// </summary>
    /// <remarks>
    /// Build and pre-release identifiers are allowed but ignored.
    /// </remarks>
    /// <param name="value">Text that contains the version.</param>
    /// <param name="version">Converted version, or <see langword="null"/> when the text is invalid.</param>
    /// <returns><see langword="true"/> if the conversion succeeds; otherwise, <see langword="false"/>.</returns>
    public static bool TryParse(string? value, out SemanticVersion? version)
    {
        version = null;

        if (string.IsNullOrWhiteSpace(value))
            return false;

        var match = VersionRegex().Match(value);

        if (!match.Success)
            return false;

        version = new SemanticVersion(
            ParseComponent(match, "major"),
            ParseComponent(match, "minor"),
            ParseComponent(match, "patch"));

        return true;
    }

    public int CompareTo(SemanticVersion? other) =>
        other is null
            ? 1
            : (Major, Minor, Patch).CompareTo((other.Major, other.Minor, other.Patch));

    /// <summary>
    /// Gets the version in the <c>major.minor.patch</c> format.
    /// </summary>
    /// <returns>The text representation of the version.</returns>
    public override string ToString() => $"{Major}.{Minor}.{Patch}";

    private static int ParseComponent(Match match, string name) =>
        int.Parse(match.Groups[name].Value, CultureInfo.InvariantCulture);

    [GeneratedRegex(
        @"^(?<major>[0-9]{1,8})\.(?<minor>[0-9]{1,8})\.(?<patch>[0-9]{1,8})(?![0-9])",
        RegexOptions.CultureInvariant)]
    private static partial Regex VersionRegex();
}
