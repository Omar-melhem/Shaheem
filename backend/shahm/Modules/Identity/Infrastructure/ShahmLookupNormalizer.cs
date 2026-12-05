using Microsoft.AspNetCore.Identity;
using Shahm.Modules.Identity.Domain;

namespace Shahm.Modules.Identity.Infrastructure;

/// <summary>
/// Makes Identity's <c>normalized_username</c> the same key as the reservation table: canonical
/// form (trimmed, phone digits converted) lower-cased. Identity uses the same normalizer for role
/// names, so seeded role rows store lower-case normalized names.
/// </summary>
internal sealed class ShahmLookupNormalizer : ILookupNormalizer
{
    public string? NormalizeName(string? name) =>
        name is null ? null : UsernameRules.Normalize(UsernameRules.Canonicalize(name));

    public string? NormalizeEmail(string? email) => email?.ToUpperInvariant();
}
