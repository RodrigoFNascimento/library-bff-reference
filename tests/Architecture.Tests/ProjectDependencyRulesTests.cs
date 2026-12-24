using System.Xml.Linq;

namespace Architecture.Tests;

/// <summary>
/// Ensures that dependencies between projects always point toward the domain.
/// </summary>
public sealed class ProjectDependencyRulesTests
{
    [Theory]
    [InlineData("Domain", "")]
    [InlineData("Application", "Domain")]
    [InlineData("Infrastructure", "Application")]
    [InlineData("WebApi", "Infrastructure")]
    public void ProjectReferences_WhenLayerIsInspected_ShouldContainOnlyInnerLayer(string project, string expected)
    {
        // Act
        var references = ReadItems(project, "ProjectReference")
            .Select(reference => Path.GetFileNameWithoutExtension(reference.Replace('\\', '/')));

        // Assert
        Assert.Equal(expected, string.Join(',', references));
    }

    [Fact]
    public void PackageReferences_WhenDomainIsInspected_ShouldBeEmpty()
    {
        // Act
        var packages = ReadItems("Domain", "PackageReference");

        // Assert
        Assert.Empty(packages);
    }

    private static IEnumerable<string> ReadItems(string project, string itemName) =>
        XDocument
            .Load(Path.Combine(FindRepositoryRoot(), "src", project, $"{project}.csproj"))
            .Descendants(itemName)
            .Select(item => item.Attribute("Include")!.Value);

    private static string FindRepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "LibraryBff.slnx")))
            directory = directory.Parent;

        return directory?.FullName
            ?? throw new DirectoryNotFoundException("The repository root was not found.");
    }
}
