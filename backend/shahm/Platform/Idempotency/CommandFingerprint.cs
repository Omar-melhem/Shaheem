using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using Shahm.Modules.Identity.Security;

namespace Shahm.Platform.Idempotency;

/// <summary>
/// Keyed HMAC-SHA256 of a command's canonical JSON. The key comes from configuration (secret store),
/// differs from the JWT key and is never persisted, so a stored fingerprint cannot be used to guess
/// a password that was part of the request.
/// </summary>
public sealed class CommandFingerprint(IOptions<AuthOptions> options)
{
    private readonly byte[] _key = Convert.FromBase64String(options.Value.IdempotencyFingerprintKey);

    public string Compute(string commandType, object input)
    {
        var canonical = commandType + "\n" + JsonSerializer.Serialize(input, input.GetType());
        return Convert.ToHexStringLower(HMACSHA256.HashData(_key, Encoding.UTF8.GetBytes(canonical)));
    }
}
