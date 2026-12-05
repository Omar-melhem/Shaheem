using Shahm.Platform.Problems;

namespace Shahm.Modules.Identity.Contracts;

/// <summary>Result of creating the identity part of an account.</summary>
public sealed record ProvisionedIdentity(Guid UserId, string Username, DateTimeOffset CreatedAt);

/// <summary>
/// Identity-owned step of Merchant/Captain provisioning, used by the Accounts module. Creates the
/// user, the single role, the shared profile and the permanent username reservation in the
/// caller's write context and transaction. Validation failures are returned, not thrown.
/// </summary>
public interface IAccountProvisioning
{
    Task<(ProvisionedIdentity? Identity, ApiFailure? Failure)> CreateAsync(
        string canonicalUsername, string password, string role, string? fullName, Guid? createdByUserId, CancellationToken ct);

    /// <summary>
    /// Renames an existing account inside the caller's transaction (D-A97, D-A101). The old name's
    /// reservation is kept (it is never released), and the new name is reserved for the same user in
    /// the same transaction; a name reserved by anyone else is refused with <c>username_unavailable</c>.
    /// Returns whether the stored name changed. The password and sessions are not touched.
    /// </summary>
    Task<(bool Changed, ApiFailure? Failure)> RenameAsync(Guid userId, string canonicalUsername, CancellationToken ct);

    /// <summary>Sets the shared profile's full name in the caller's write context. Returns whether it changed.</summary>
    Task<bool> SetFullNameAsync(Guid userId, string? fullName, CancellationToken ct);
}
