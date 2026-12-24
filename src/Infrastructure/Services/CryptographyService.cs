using Application.Services.Cryptography;
using Infrastructure.Settings;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Text;

namespace Infrastructure.Services;

internal sealed class CryptographyService : ICryptographyService
{
    private readonly byte[] _pseudonymKey;

    public CryptographyService(IOptions<EbookPartnerSettings> options) =>
        _pseudonymKey = Encoding.UTF8.GetBytes(options.Value.PseudonymKey);

    // HMAC prevents the identifier from being guessed by brute force without knowing the key.
    public string Pseudonymize(string value) =>
        Convert.ToHexStringLower(HMACSHA256.HashData(_pseudonymKey, Encoding.UTF8.GetBytes(value)));
}
