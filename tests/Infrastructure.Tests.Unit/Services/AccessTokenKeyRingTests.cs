using Infrastructure.Services;
using Infrastructure.Settings;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

namespace Infrastructure.Tests.Unit.Services;

public sealed class AccessTokenKeyRingTests : IDisposable
{
    private readonly DirectoryInfo _directory = Directory.CreateTempSubdirectory();
    private readonly SigningCertificateProvider _signingCertificateProvider = new(
        new CertificateSettings { UseEphemeral = true },
        new FakeTimeProvider(DateTimeOffset.UtcNow));

    public void Dispose()
    {
        _signingCertificateProvider.Dispose();
        _directory.Delete(recursive: true);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void GetCertificates_WhenThereIsAnAdditionalOne_ShouldReturnItAfterTheSigningOne(bool isPem)
    {
        // Arrange
        using var rsa = RSA.Create(2048);
        using var additional = CreateCertificate(new CertificateRequest(
            "CN=additional",
            rsa,
            HashAlgorithmName.SHA256,
            RSASignaturePadding.Pkcs1));
        using var sut = CreateKeyRing(Save(additional, isPem));

        // Act
        var result = sut.GetCertificates();

        // Assert
        Assert.Equal(
            [_signingCertificateProvider.GetCertificate().Value.Thumbprint, additional.Thumbprint],
            result.Value.Select(certificate => certificate.Thumbprint));
    }

    [Fact]
    public void GetCertificates_WhenTheAdditionalOneIsTheSigningOne_ShouldNotRepeatIt()
    {
        // Arrange
        using var sut = CreateKeyRing(Save(_signingCertificateProvider.GetCertificate().Value, isPem: true));

        // Act
        var result = sut.GetCertificates();

        // Assert
        Assert.Single(result.Value);
    }

    [Fact]
    public void GetCertificates_WhenAnAdditionalOneIsMissing_ShouldFail()
    {
        // Arrange
        using var sut = CreateKeyRing(Path.Combine(_directory.FullName, "missing.pem"));

        // Act
        var result = sut.GetCertificates();

        // Assert
        Assert.Equal("An additional public certificate could not be read.", Assert.Single(result.Errors).Message);
    }

    [Fact]
    public void GetCertificates_WhenAnAdditionalOneIsNotRsa_ShouldFail()
    {
        // Arrange
        using var ecdsa = ECDsa.Create(ECCurve.NamedCurves.nistP256);
        using var additional = CreateCertificate(new CertificateRequest(
            "CN=additional",
            ecdsa,
            HashAlgorithmName.SHA256));
        using var sut = CreateKeyRing(Save(additional, isPem: true));

        // Act
        var result = sut.GetCertificates();

        // Assert
        Assert.Equal(
            "An additional public certificate does not have an RSA key.",
            Assert.Single(result.Errors).Message);
    }

    private static X509Certificate2 CreateCertificate(CertificateRequest request) =>
        request.CreateSelfSigned(DateTimeOffset.UtcNow.AddMinutes(-5), DateTimeOffset.UtcNow.AddDays(1));

    private string Save(X509Certificate2 certificate, bool isPem)
    {
        var path = Path.Combine(_directory.FullName, "additional.cer");

        if (isPem)
            File.WriteAllText(path, certificate.ExportCertificatePem());
        else
            File.WriteAllBytes(path, certificate.Export(X509ContentType.Cert));

        return path;
    }

    private AccessTokenKeyRing CreateKeyRing(params string[] paths) =>
        new(
            _signingCertificateProvider,
            Options.Create(new JwtSettings { AdditionalPublicCertificates = paths }));
}
