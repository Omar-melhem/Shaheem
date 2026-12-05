using System.Net;
using Shahm.IntegrationTests.Infrastructure;
using Shahm.Modules.Identity.Domain;

namespace Shahm.IntegrationTests;

/// <summary>Shared helpers: a sign-in attempt from a given TCP peer with optional forwarded metadata.</summary>
internal static class ForwardedRequests
{
    /// <summary>Two permits per client address per hour make the limiter's identity observable.</summary>
    public static Dictionary<string, string?> TightIpLimit() => new()
    {
        ["Auth:RateLimits:LoginPerIpPermits"] = "2",
        ["Auth:RateLimits:WindowSeconds"] = "3600",
    };

    /// <summary>Signs in as a fresh unknown username (so only the per-IP limit can trip) and returns the status.</summary>
    public static async Task<HttpStatusCode> AttemptAsync(HttpClient client, string peer, string? forwardedFor = null, string? forwardedProto = null)
    {
        using var request = ApiClient.LoginRequest(ApiClient.NewUsername("fwd"), "wrong password attempt", ClientTypes.CaptainMobile);
        request.Headers.Add(TestPeerAddressStartupFilter.HeaderName, peer);
        if (forwardedFor is not null) request.Headers.Add("X-Forwarded-For", forwardedFor);
        if (forwardedProto is not null) request.Headers.Add("X-Forwarded-Proto", forwardedProto);
        using var response = await client.SendAsync(request);
        return response.StatusCode;
    }
}

/// <summary>No trusted proxy configured (the default): forwarded headers never change the limiter identity.</summary>
public sealed class ForwardedHeadersWithoutProxyTests : IAsyncLifetime
{
    private readonly ShahmApiFactory _factory = new() { Overrides = ForwardedRequests.TightIpLimit() };

    public ValueTask InitializeAsync() => _factory.InitializeAsync();
    public ValueTask DisposeAsync() => _factory.DisposeAsync();

    [Fact]
    public async Task Direct_clients_cannot_escape_the_ip_limit_by_rotating_forwarded_for()
    {
        using var client = _factory.Client();
        const string peer = "198.51.100.7";
        Assert.Equal(HttpStatusCode.Unauthorized, await ForwardedRequests.AttemptAsync(client, peer, "203.0.113.1", "https"));
        Assert.Equal(HttpStatusCode.Unauthorized, await ForwardedRequests.AttemptAsync(client, peer, "203.0.113.2", "https"));
        // A third forged address would be a fresh bucket if the header were trusted.
        Assert.Equal(HttpStatusCode.TooManyRequests, await ForwardedRequests.AttemptAsync(client, peer, "203.0.113.3", "https"));
        Assert.Equal(HttpStatusCode.TooManyRequests, await ForwardedRequests.AttemptAsync(client, peer));
    }

    [Fact]
    public async Task Forwarded_for_cannot_drain_another_clients_bucket()
    {
        using var client = _factory.Client();
        // An attacker naming a victim's address in X-Forwarded-For only spends its own permits.
        for (var i = 0; i < 3; i++) await ForwardedRequests.AttemptAsync(client, "198.51.100.66", "198.51.100.77");
        Assert.Equal(HttpStatusCode.Unauthorized, await ForwardedRequests.AttemptAsync(client, "198.51.100.77"));
    }
}

/// <summary>One trusted proxy configured: only that exact peer may supply the client address.</summary>
public sealed class ForwardedHeadersWithTrustedProxyTests : IAsyncLifetime
{
    private const string Proxy = "10.20.30.40";
    private readonly ShahmApiFactory _factory;

    public ForwardedHeadersWithTrustedProxyTests()
    {
        var overrides = ForwardedRequests.TightIpLimit();
        overrides["Network:TrustedProxies:0"] = Proxy;
        _factory = new ShahmApiFactory { Overrides = overrides };
    }

    public ValueTask InitializeAsync() => _factory.InitializeAsync();
    public ValueTask DisposeAsync() => _factory.DisposeAsync();

    [Fact]
    public async Task Untrusted_peers_are_limited_by_their_own_address_whatever_they_forward()
    {
        using var client = _factory.Client();
        const string peer = "198.51.100.9";
        Assert.Equal(HttpStatusCode.Unauthorized, await ForwardedRequests.AttemptAsync(client, peer, "203.0.113.11"));
        Assert.Equal(HttpStatusCode.Unauthorized, await ForwardedRequests.AttemptAsync(client, peer, "203.0.113.12"));
        Assert.Equal(HttpStatusCode.TooManyRequests, await ForwardedRequests.AttemptAsync(client, peer, "203.0.113.13"));
        // Pretending to be the proxy inside the header does not help either.
        Assert.Equal(HttpStatusCode.TooManyRequests, await ForwardedRequests.AttemptAsync(client, peer, Proxy));
    }

    [Fact]
    public async Task The_trusted_proxy_supplies_the_client_address_used_by_the_limiter()
    {
        using var client = _factory.Client();
        Assert.Equal(HttpStatusCode.Unauthorized, await ForwardedRequests.AttemptAsync(client, Proxy, "203.0.113.21"));
        Assert.Equal(HttpStatusCode.Unauthorized, await ForwardedRequests.AttemptAsync(client, Proxy, "203.0.113.21"));
        Assert.Equal(HttpStatusCode.TooManyRequests, await ForwardedRequests.AttemptAsync(client, Proxy, "203.0.113.21"));
        // A different real client behind the same proxy has its own bucket.
        Assert.Equal(HttpStatusCode.Unauthorized, await ForwardedRequests.AttemptAsync(client, Proxy, "203.0.113.22"));
        // Only the entry appended by the trusted proxy counts; a client-forged left-hand entry is ignored.
        Assert.Equal(HttpStatusCode.TooManyRequests, await ForwardedRequests.AttemptAsync(client, Proxy, "192.0.2.99, 203.0.113.21"));
    }
}

/// <summary>Misconfiguration fails at startup instead of silently trusting the wrong peers.</summary>
public sealed class TrustedProxyConfigurationTests
{
    [Fact]
    public async Task A_host_name_or_range_in_the_trust_list_stops_startup()
    {
        await using var factory = new ShahmApiFactory
        {
            CreateDatabase = false,
            Overrides = new() { ["ConnectionStrings:Shahm"] = "Host=127.0.0.1;Port=1;Database=none", ["Network:TrustedProxies:0"] = "proxy.internal" },
        };
        var error = Assert.ThrowsAny<Exception>(() => factory.CreateClient());
        Assert.Contains("Network:TrustedProxies", error.ToString());
    }
}
