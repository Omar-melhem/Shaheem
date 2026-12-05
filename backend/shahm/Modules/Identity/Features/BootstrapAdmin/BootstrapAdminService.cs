using Microsoft.EntityFrameworkCore;
using Shahm.Modules.Identity.Contracts;
using Shahm.Modules.Identity.Domain;
using Shahm.Modules.Identity.Infrastructure;
using Shahm.Platform.Audit;
using Shahm.Platform.Persistence;

namespace Shahm.Modules.Identity.Features.BootstrapAdmin;

public enum BootstrapStatus
{
    Created,
    AlreadyBootstrapped,
    UsernameInvalid,
    PasswordRejected,
    PasswordMissing,
    ConflictExistingAccount,
    ConflictDifferentAdmin,
}

public sealed record BootstrapResult(BootstrapStatus Status, Guid? UserId = null, string? Username = null, IReadOnlyList<string>? Errors = null);

/// <summary>
/// Creates the first Admin through the normal provisioning path (user, Admin role, profile,
/// reservation, audit). Repeat-safe and concurrency-safe: a transaction-scoped advisory lock
/// serializes bootstraps; a repeat for the same Admin changes nothing (the password is never
/// overwritten); a different requested name after bootstrap, or a name already used by any other
/// account, is a conflict. Only an operator command calls this; there is no HTTP route.
/// </summary>
public sealed class BootstrapAdminService(ShahmDbContext db, IAccountProvisioning provisioning, AuditWriter audit)
{
    /// <summary>Arbitrary constant key for <c>pg_advisory_xact_lock</c>.</summary>
    private const long BootstrapLockKey = 0x5348_414D_0001;

    public async Task<BootstrapResult> RunAsync(string rawUsername, Func<CancellationToken, Task<string?>> passwordProvider, CancellationToken ct)
    {
        var username = UsernameRules.Canonicalize(rawUsername);
        if (UsernameRules.Validate(username) is { } error) return new BootstrapResult(BootstrapStatus.UsernameInvalid, Errors: [error]);
        var normalized = UsernameRules.Normalize(username);

        // Read-only pre-check so the password is requested only when an account will be created.
        var pre = await DecideAsync(normalized, ct);
        if (pre is not null) return pre;

        var password = await passwordProvider(ct);
        if (string.IsNullOrEmpty(password)) return new BootstrapResult(BootstrapStatus.PasswordMissing);

        await using var tx = await db.Database.BeginTransactionAsync(ct);
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock({BootstrapLockKey})", ct);
        var decided = await DecideAsync(normalized, ct); // Re-check under the lock.
        if (decided is not null)
        {
            await tx.RollbackAsync(ct);
            return decided;
        }

        var (identity, failure) = await provisioning.CreateAsync(username, password, ShahmRoles.Admin, null, null, ct);
        if (failure is not null)
        {
            await tx.RollbackAsync(ct);
            var codes = failure.Errors?.Values.SelectMany(v => v).ToList() ?? [failure.Kind.Code];
            return failure.Kind.Code == "password_policy_violation"
                ? new BootstrapResult(BootstrapStatus.PasswordRejected, Errors: codes)
                : new BootstrapResult(BootstrapStatus.ConflictExistingAccount, Errors: codes);
        }
        audit.Add(AuditTypes.AdminBootstrapped, AuditTypes.Success, subject: identity!.UserId, reason: "operator_bootstrap");
        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        return new BootstrapResult(BootstrapStatus.Created, identity.UserId, identity.Username);
    }

    private async Task<BootstrapResult?> DecideAsync(string normalized, CancellationToken ct)
    {
        var adminRoleId = ShahmRoles.SeedIds[ShahmRoles.Admin];
        var admins = await db.Users.AsNoTracking()
            .Where(u => db.UserRoles.Any(ur => ur.UserId == u.Id && ur.RoleId == adminRoleId))
            .Select(u => new { u.Id, u.UserName, u.NormalizedUserName }).ToListAsync(ct);
        if (admins.Count > 0)
        {
            var same = admins.FirstOrDefault(a => a.NormalizedUserName == normalized);
            return same is not null
                ? new BootstrapResult(BootstrapStatus.AlreadyBootstrapped, same.Id, same.UserName)
                : new BootstrapResult(BootstrapStatus.ConflictDifferentAdmin);
        }
        var taken = await db.Set<UsernameReservation>().AnyAsync(r => r.NormalizedUsername == normalized, ct)
                    || await db.Users.AnyAsync(u => u.NormalizedUserName == normalized, ct);
        return taken ? new BootstrapResult(BootstrapStatus.ConflictExistingAccount) : null;
    }
}
