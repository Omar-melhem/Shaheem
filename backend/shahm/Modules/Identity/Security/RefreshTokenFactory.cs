using System.Security.Cryptography;
using System.Text;

namespace Shahm.Modules.Identity.Security;

/// <summary>
/// Opaque refresh credentials: 32 random bytes, base64url. Only the SHA-256 digest is stored; the
/// value is high-entropy, so an unsalted digest cannot be reversed by guessing.
/// </summary>
public static class RefreshTokenFactory
{
    private const int MaxEncodedLength = 64;

    public static (string Value, string Hash) Create()
    {
        var value = Base64UrlEncode(RandomNumberGenerator.GetBytes(32));
        return (value, Hash(value));
    }

    public static string Hash(string value) => Convert.ToHexStringLower(SHA256.HashData(Encoding.ASCII.GetBytes(value)));

    /// <summary>Cheap syntactic check so obviously malformed input never reaches the database.</summary>
    public static bool LooksValid(string? value) =>
        value is { Length: > 0 and <= MaxEncodedLength } && value.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_');

    private static string Base64UrlEncode(byte[] bytes) =>
        Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
}
