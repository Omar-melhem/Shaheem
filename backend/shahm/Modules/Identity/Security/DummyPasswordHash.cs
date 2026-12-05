using System.Security.Cryptography;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Shahm.Modules.Identity.Domain;

namespace Shahm.Modules.Identity.Security;

/// <summary>
/// A hash of a random value made once at startup with the real Identity hasher. Verifying against it
/// costs the same as a real verification, so unknown and locked accounts take comparable time.
/// </summary>
public sealed class DummyPasswordHash
{
    private readonly IPasswordHasher<ShahmUser> _hasher;
    private readonly ShahmUser _user = new();
    private readonly string _hash;

    /// <summary>
    /// Builds its own stateless hasher from the singleton hasher options (the registered
    /// <see cref="IPasswordHasher{TUser}"/> is scoped), so the work factor matches real verifications.
    /// </summary>
    public DummyPasswordHash(IOptions<PasswordHasherOptions> hasherOptions)
    {
        _hasher = new PasswordHasher<ShahmUser>(hasherOptions);
        _hash = _hasher.HashPassword(_user, Convert.ToBase64String(RandomNumberGenerator.GetBytes(24)));
    }

    /// <summary>Spends one real verification on the dummy hash; the result is discarded.</summary>
    public void Verify(string password) => _hasher.VerifyHashedPassword(_user, _hash, password);
}
