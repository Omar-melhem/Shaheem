using System.Text;
using System.Text.RegularExpressions;

namespace Shahm.Modules.Identity.Domain;

/// <summary>
/// Username contract from D-A65 and its supplement: 4–30 ASCII letters, digits, underscore or dot;
/// only the edges are trimmed; a 10-digit phone-shaped name typed with Arabic-Indic or Extended
/// Arabic-Indic digits becomes Latin digits (leading zero kept). Comparison is case-insensitive.
/// Hyphens and 3-character names allowed by the web prototype are NOT accepted (documented drift).
/// </summary>
public static partial class UsernameRules
{
    public const int MinLength = 4;
    public const int MaxLength = 30;
    private const int PhoneDigits = 10;

    [GeneratedRegex("^[A-Za-z0-9_.]+$", RegexOptions.CultureInvariant)]
    private static partial Regex AllowedCharacters();

    /// <summary>Trims the edges and converts an all-digit 10-character value to Latin digits.</summary>
    public static string Canonicalize(string? raw)
    {
        var trimmed = (raw ?? "").Trim();
        if (trimmed.Length != PhoneDigits) return trimmed;

        var builder = new StringBuilder(PhoneDigits);
        foreach (var ch in trimmed)
        {
            var latin = ToLatinDigit(ch);
            if (latin is null) return trimmed; // Not entirely digits: leave unchanged.
            builder.Append(latin.Value);
        }
        return builder.ToString();
    }

    /// <summary>Returns a stable field error code, or null when the canonical username is valid.</summary>
    public static string? Validate(string canonical)
    {
        if (canonical.Length == 0) return "username_required";
        if (canonical.Length is < MinLength or > MaxLength) return "username_length";
        if (!AllowedCharacters().IsMatch(canonical)) return "username_characters";
        return null;
    }

    /// <summary>The case-insensitive key used for uniqueness and permanent reservation.</summary>
    public static string Normalize(string canonical) => canonical.ToLowerInvariant();

    private static char? ToLatinDigit(char ch) => ch switch
    {
        >= '0' and <= '9' => ch,
        >= '٠' and <= '٩' => (char)('0' + (ch - '٠')),
        >= '۰' and <= '۹' => (char)('0' + (ch - '۰')),
        _ => null,
    };
}
