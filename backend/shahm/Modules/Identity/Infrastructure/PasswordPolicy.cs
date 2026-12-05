using System.Reflection;
using System.Text;
using Microsoft.Extensions.Options;
using Shahm.Modules.Identity.Security;

namespace Shahm.Modules.Identity.Infrastructure;

/// <summary>
/// Policy for passwords an Admin sets (create and reset). It is never applied at sign-in
/// (D-A65 supplement). Length counts Unicode code points; spaces and passphrases are allowed; there
/// are no composition rules. Passwords are checked locally only and are never normalized or sent
/// to an external service.
/// </summary>
public sealed class PasswordPolicy
{
    private readonly PasswordPolicyOptions _options;
    private readonly HashSet<string> _blocked;

    public PasswordPolicy(IOptions<AuthOptions> options)
    {
        _options = options.Value.Password;
        _blocked = LoadBlocklist();
    }

    public int MinCodePoints => _options.MinCodePoints;
    public int MaxCodePoints => _options.MaxCodePoints;

    /// <summary>Returns field error codes; empty when the password is acceptable.</summary>
    public IReadOnlyList<string> Validate(string? password, string? username)
    {
        if (string.IsNullOrEmpty(password)) return ["password_required"];

        var codePoints = password.EnumerateRunes().Count();
        if (codePoints < _options.MinCodePoints) return ["password_too_short"];
        if (codePoints > _options.MaxCodePoints) return ["password_too_long"];

        var errors = new List<string>();
        var folded = password.ToLowerInvariant();
        if (_blocked.Contains(folded) || IsSingleRepeatedRune(password) || IsRepeatedBlockedWord(folded))
            errors.Add("password_too_common");
        if (!string.IsNullOrEmpty(username) && folded.Contains(username.ToLowerInvariant(), StringComparison.Ordinal))
            errors.Add("password_contains_username");
        return errors;
    }

    private static bool IsSingleRepeatedRune(string password)
    {
        Rune? first = null;
        foreach (var rune in password.EnumerateRunes())
        {
            first ??= rune;
            if (rune != first) return false;
        }
        return true;
    }

    /// <summary>Catches padding such as "passwordpassword" built from a blocked word.</summary>
    private bool IsRepeatedBlockedWord(string folded)
    {
        for (var size = 3; size <= folded.Length / 2; size++)
        {
            if (folded.Length % size != 0) continue;
            var unit = folded[..size];
            if (!_blocked.Contains(unit)) continue;
            var repeated = string.Concat(Enumerable.Repeat(unit, folded.Length / size));
            if (repeated == folded) return true;
        }
        return false;
    }

    private static HashSet<string> LoadBlocklist()
    {
        var assembly = Assembly.GetExecutingAssembly();
        var name = assembly.GetManifestResourceNames().Single(n => n.EndsWith("common-passwords.txt", StringComparison.Ordinal));
        using var stream = assembly.GetManifestResourceStream(name)!;
        using var reader = new StreamReader(stream);
        var set = new HashSet<string>(StringComparer.Ordinal);
        while (reader.ReadLine() is { } line)
        {
            var entry = line.Trim();
            if (entry.Length == 0 || entry.StartsWith('#')) continue;
            set.Add(entry.ToLowerInvariant());
        }
        return set;
    }
}
