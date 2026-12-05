using System.Threading.RateLimiting;
using Microsoft.Extensions.Options;

namespace Shahm.Modules.Identity.Security;

/// <summary>
/// Candidate-account throttle: limits sign-in attempts per normalized username, whether or not the
/// account exists, so the response never reveals existence. Complements the per-network limit
/// applied by the ASP.NET Core rate limiter and Identity lockout. Single-instance (in memory).
/// </summary>
public sealed class LoginThrottle : IDisposable
{
    private readonly PartitionedRateLimiter<string> _limiter;

    public LoginThrottle(IOptions<AuthOptions> options)
    {
        var limits = options.Value.RateLimits;
        _limiter = PartitionedRateLimiter.Create<string, string>(username =>
            RateLimitPartition.GetFixedWindowLimiter(username, _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = limits.LoginPerUsernamePermits,
                Window = TimeSpan.FromSeconds(limits.WindowSeconds),
                QueueLimit = 0,
                AutoReplenishment = true,
            }));
    }

    public bool TryAcquire(string normalizedUsername, out TimeSpan? retryAfter)
    {
        using var lease = _limiter.AttemptAcquire(normalizedUsername);
        retryAfter = lease.TryGetMetadata(MetadataName.RetryAfter, out var value) ? value : null;
        return lease.IsAcquired;
    }

    public void Dispose() => _limiter.Dispose();
}
