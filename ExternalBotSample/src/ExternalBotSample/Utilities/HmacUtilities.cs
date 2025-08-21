using System.Security.Cryptography;
using System.Text;

namespace ExternalBotSample.Utilities;

public static class HmacUtilities
{
    public static string Sign(string stringToSign, string secret)
    {
        var secretBytes = Encoding.UTF8.GetBytes(secret);
        using var hmacSha256 = new HMACSHA256(secretBytes);
        var stringToSignBytes = Encoding.UTF8.GetBytes(stringToSign);
        var signatureBytes = hmacSha256.ComputeHash(stringToSignBytes);
        var signature = Convert.ToBase64String(signatureBytes);
        return signature;
    }
}