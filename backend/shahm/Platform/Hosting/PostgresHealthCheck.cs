using Microsoft.Extensions.Diagnostics.HealthChecks;
using Shahm.Platform.Persistence;

namespace Shahm.Platform.Hosting;

/// <summary>Readiness: the primary PostgreSQL database accepts connections.</summary>
internal sealed class PostgresHealthCheck(ShahmDbContext db) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken ct = default) =>
        await db.Database.CanConnectAsync(ct) ? HealthCheckResult.Healthy() : HealthCheckResult.Unhealthy("PostgreSQL unavailable.");
}
