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
}
