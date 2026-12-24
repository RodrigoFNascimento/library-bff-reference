using Application.Models.Client;
using Application.Reasons;
using Application.Reasons.Security;
using FluentResults;

namespace WebApi.Tests.Unit;

public sealed class ResultMappingTests
{
    public static TheoryData<string, int, string?> SecurityCases => new()
    {
        { SecurityFailures.InvalidCredentials.Value, 401, "Bearer realm=\"api\"" },
        { SecurityFailures.InvalidRefreshToken.Value, 401, "Bearer realm=\"api\"" },
        { SecurityFailures.InvalidAppAttestation.Value, 403, null },
        { SecurityFailures.InvalidPin.Value, 422, null },
        { SecurityFailures.AuthenticationTemporarilyBlocked.Value, 429, null }
    };

    [Theory]
    [MemberData(nameof(SecurityCases))]
    public async Task Map_WhenErrorIsSecurity_ShouldReturnStatusAndCode(
        string code,
        int expectedStatus,
        string? expectedChallenge)
    {
        // Arrange
        var result = Result.Fail(new SecurityError("message", new SecurityFailureCode(code)));

        // Act
        var (response, body) = await HttpResults.ExecuteAsync(HttpResults.Mapper.Map(result));

        // Assert
        Assert.Equal(expectedStatus, response.StatusCode);
        Assert.Equal(code, body.GetProperty("code").GetString());
        Assert.Equal(expectedChallenge ?? string.Empty, response.Headers.WWWAuthenticate.ToString());
    }

    [Fact]
    public async Task Map_WhenContentIsNotFound_ShouldReturn404()
    {
        // Act
        var (response, body) = await HttpResults.ExecuteAsync(
            HttpResults.Mapper.Map(Result.Fail(new ContentNotFoundError("does not exist"))));

        // Assert
        Assert.Equal(404, response.StatusCode);
        Assert.Equal("does not exist", body.GetProperty("detail").GetString());
    }

    [Fact]
    public async Task Map_WhenRuleIsViolated_ShouldReturn422()
    {
        // Act
        var (response, body) = await HttpResults.ExecuteAsync(
            HttpResults.Mapper.Map(Result.Fail(new BusinessError("rule"))));

        // Assert
        Assert.Equal(422, response.StatusCode);
        Assert.Equal("rule", body.GetProperty("detail").GetString());
    }

    [Fact]
    public async Task Map_WhenUpgradeIsRequired_ShouldInformMinimumVersion()
    {
        // Act
        var (response, _) = await HttpResults.ExecuteAsync(
            HttpResults.Mapper.Map(Result.Fail(new ClientUpgradeRequiredError(new SemanticVersion(2, 1, 0)))));

        // Assert
        Assert.Equal(426, response.StatusCode);
        Assert.Equal("2.1.0", response.Headers["Minimum-Version"].ToString());
    }

    [Fact]
    public async Task Map_WhenRequestIsInvalid_ShouldReturnFieldErrors()
    {
        // Act
        var (response, body) = await HttpResults.ExecuteAsync(
            HttpResults.Mapper.Map(Result.Fail(new ValidationError("field", "required"))));

        // Assert
        Assert.Equal(400, response.StatusCode);
        Assert.Equal("required", body.GetProperty("errors").GetProperty("field")[0].GetString());
    }

    [Fact]
    public async Task Map_WhenErrorIsUnexpected_ShouldHideInternalMessage()
    {
        // Act
        var (response, body) = await HttpResults.ExecuteAsync(
            HttpResults.Mapper.Map(Result.Fail(new Error("internal-server:1433"))));

        // Assert
        Assert.Equal(500, response.StatusCode);
        Assert.DoesNotContain("internal-server", body.GetRawText());
    }
}
