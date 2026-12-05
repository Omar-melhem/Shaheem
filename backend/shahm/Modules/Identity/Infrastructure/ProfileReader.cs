using Microsoft.EntityFrameworkCore;
using Shahm.Modules.Identity.Domain;
using Shahm.Platform.Persistence;

namespace Shahm.Modules.Identity.Infrastructure;

/// <summary>Reads the safe account fields shown to the signed-in user. Never reads password data.</summary>
public sealed class ProfileReader(ShahmDbContext db)
{
    public Task<string?> FullNameAsync(Guid userId, CancellationToken ct) =>
        db.Set<UserProfile>().AsNoTracking().Where(p => p.UserId == userId).Select(p => p.FullName).SingleOrDefaultAsync(ct);

    public async Task<(string Username, string? FullName)?> AccountAsync(Guid userId, CancellationToken ct)
    {
        var row = await db.Users.AsNoTracking().Where(u => u.Id == userId)
            .Select(u => new { u.UserName, FullName = db.Set<UserProfile>().Where(p => p.UserId == u.Id).Select(p => p.FullName).FirstOrDefault() })
            .SingleOrDefaultAsync(ct);
        return row is null ? null : (row.UserName!, row.FullName);
    }
}
