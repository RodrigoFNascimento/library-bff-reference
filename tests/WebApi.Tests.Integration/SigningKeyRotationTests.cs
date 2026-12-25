using Microsoft.AspNetCore.Hosting;
using System.Net;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;

namespace WebApi.Tests.Integration;

/// <summary>
/// Exercises the replacement of the certificate that signs the access tokens.
/// </summary>
public sealed class SigningKeyRotationTests : IDisposable
{
    private readonly DirectoryInfo _directory = Directory.CreateTempSubdirectory();
    private readonly LibraryBffFixture _fixture;

    public SigningKeyRotationTests(LibraryBffFixture fixture)
    {
        _fixture = fixture;
        CreateCertificate("old");
        CreateCertificate("new");
    }

    private static CancellationToken CancellationToken => TestContext.Current.CancellationToken;

    public void Dispose() => _directory.Delete(recursive: true);

    [Theory]
    [InlineData("old", HttpStatusCode.OK, 2)]
    [InlineData(null, HttpStatusCode.Unauthorized, 1)]
    public async Task Token_WhenSigningCertificateIsReplaced_ShouldBeAcceptedOnlyWhileTheOldOneIsListed(
        string? additional,
        HttpStatusCode expectedStatus,
        int expectedKeys)
    {
        // Arrange
        var oldInstance = await _fixture.CreateMemberClientAsync("ana", UseCertificates("old", additional: null));
        var newInstance = await _fixture.CreateMemberClientAsync("ana", UseCertificates("new", additional));
        var newToken = newInstance.DefaultRequestHeaders.Authorization;

        // Act
        newInstance.DefaultRequestHeaders.Authorization = oldInstance.DefaultRequestHeaders.Authorization;
        var oldTokenResponse = await newInstance.GetAsync("/v1/home/digital", CancellationToken);
        newInstance.DefaultRequestHeaders.Authorization = newToken;
        var newTokenResponse = await newInstance.GetAsync("/v1/home/digital", CancellationToken);
        var jwks = await newInstance.GetFromJsonAsync<JsonElement>("/.well-known/jwks.json", CancellationToken);

        // Assert
        Assert.Equal(expectedStatus, oldTokenResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, newTokenResponse.StatusCode);
        Assert.Equal(expectedKeys, jwks.GetProperty("keys").GetArrayLength());
    }

    private Action<IWebHostBuilder> UseCertificates(string signing, string? additional) =>
        builder =>
        {
            builder
                .UseSetting("Jwt:SigningCertificate:UseEphemeral", "false")
                .UseSetting("Jwt:SigningCertificate:FilePath", GetPath($"{signing}.pfx"));

            if (additional is not null)
                builder.UseSetting("Jwt:AdditionalPublicCertificates:0", GetPath($"{additional}.pem"));
        };

    private void CreateCertificate(string name)
    {
        using var rsa = RSA.Create(2048);
        using var certificate = new CertificateRequest(
            $"CN={name}",
            rsa,
            HashAlgorithmName.SHA256,
            RSASignaturePadding.Pkcs1)
            .CreateSelfSigned(DateTimeOffset.UtcNow.AddMinutes(-5), DateTimeOffset.UtcNow.AddDays(1));

        File.WriteAllBytes(GetPath($"{name}.pfx"), certificate.Export(X509ContentType.Pfx));
        File.WriteAllText(GetPath($"{name}.pem"), certificate.ExportCertificatePem());
    }

    private string GetPath(string fileName) => Path.Combine(_directory.FullName, fileName);
}
