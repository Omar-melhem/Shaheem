using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Shahm.Modules.Identity.Contracts;
using Shahm.Modules.Identity.Domain;
using Shahm.Platform.Persistence;
using Shahm.Platform.Problems;

namespace Shahm.Modules.Identity.Infrastructure;

/// <inheritdoc />
internal sealed class AccountProvisioning(
    UserManager<ShahmUser> users, ShahmDbContext db, PasswordPolicy passwords, TimeProvider clock) : IAccountProvisioning
{
    public async Task<(ProvisionedIdentity? Identity, ApiFailure? Failure)> CreateAsync(
        string canonicalUsername, string password, string role, string? fullName, Guid? createdByUserId, CancellationToken ct)
    {
        if (db.Database.CurrentTransaction is null)
            throw new InvalidOperationException("Account provisioning must run inside the command transaction.");

        var normalized = UsernameRules.Normalize(canonicalUsername);
        var passwordErrors = passwords.Validate(password, canonicalUsername);
        if (passwordErrors.Count > 0)
            return (null, ApiFailure.Field(ApiProblems.PasswordPolicyViolation, "password", [.. passwordErrors]));

        // Reservation first: a name ever used by any account is never given out again (D-A97, D-P45 proposal).
        if (await db.Set<UsernameReservation>().AnyAsync(r => r.NormalizedUsername == normalized, ct))
            return (null, ApiFailure.Field(ApiProblems.UsernameUnavailable, "username", "username_unavailable"));

        var now = clock.GetUtcNow();
        var user = new ShahmUser
        {
            Id = Guid.NewGuid(),
            UserName = canonicalUsername,
            IsActive = true,
            CreatedAt = now,
            UpdatedAt = now,
            CreatedByUserId = createdByUserId,
            LockoutEnabled = true,
        };
        var created = await users.CreateAsync(user, password);
        if (!created.Succeeded)
        {
            if (created.Errors.Any(e => e.Code == nameof(IdentityErrorDescriber.DuplicateUserName)))
                return (null, ApiFailure.Field(ApiProblems.UsernameUnavailable, "username", "username_unavailable"));
            throw new InvalidOperationException("Identity rejected the account: " + string.Join(",", created.Errors.Select(e => e.Code)));
        }
        var roleResult = await users.AddToRoleAsync(user, role);
        if (!roleResult.Succeeded)
            throw new InvalidOperationException("Role assignment failed: " + string.Join(",", roleResult.Errors.Select(e => e.Code)));

        db.Set<UsernameReservation>().Add(new UsernameReservation { NormalizedUsername = normalized, UserId = user.Id, ReservedAt = now });
        db.Set<UserProfile>().Add(new UserProfile { UserId = user.Id, FullName = fullName, UpdatedAt = now });
        return (new ProvisionedIdentity(user.Id, user.UserName, now), null);
    }
}
