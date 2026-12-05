using System.Security.Cryptography;
using System.Text;
using Shahm.Platform.Problems;

namespace Shahm.Platform.Hosting;

/// <summary>Small request helpers shared by the module endpoints.</summary>
public static class RequestHelpers
{
    /// <summary>
    /// Parses a route id. Returns null on success; otherwise the <c>400 validation_failed</c> result
    /// with <c>{field}_invalid</c>, matching the R1 <c>user_id_invalid</c> convention.
    /// </summary>
    public static IResult? ParseId(string raw, string field, HttpContext http, out Guid id) =>
        Guid.TryParse(raw, out id) ? null
            : ApiProblems.Result(ApiProblems.ValidationFailed, http, new Dictionary<string, string[]> { [field] = [ToCode(field) + "_invalid"] });

    /// <summary>Trims a text field and turns blank into null.</summary>
    public static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    /// <summary>camelCase field name → snake_case code prefix (merchantId → merchant_id).</summary>
    private static string ToCode(string field)
    {
        var sb = new StringBuilder(field.Length + 4);
        foreach (var ch in field)
        {
            if (char.IsUpper(ch)) sb.Append('_').Append(char.ToLowerInvariant(ch));
            else sb.Append(ch);
        }
        return sb.ToString();
    }
}

/// <summary>
/// Opaque version of the rows a preview was computed from. The confirm call sends it back and is
/// refused with <c>409 preview_outdated</c> when the recomputed value differs (D-A95, D-A100).
/// </summary>
public static class PlanVersion
{
    /// <summary>SHA-256 over the ordered lines, as lowercase hex.</summary>
    public static string Compute(IEnumerable<string> lines)
    {
        var joined = string.Join('\n', lines.Order(StringComparer.Ordinal));
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(joined)));
    }
}
