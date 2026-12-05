using System.Net;
using Microsoft.AspNetCore.HttpOverrides;

namespace Shahm.Platform.Hosting;

/// <summary>
/// Forwarded-header trust (<c>Network:TrustedProxies</c>): a list of exact IP addresses of the
/// immediate reverse proxies in front of the API. Only a request whose direct peer is one of them
/// may set the client address and scheme through <c>X-Forwarded-For</c>/<c>X-Forwarded-Proto</c>.
/// With an empty list, forwarded headers are ignored entirely, so the login/refresh IP limiter
/// always keys on the real connection address.
/// </summary>
public static class TrustedProxies
{
    public const string SectionName = "Network:TrustedProxies";

    /// <summary>Reads and validates the configured proxy addresses; an invalid entry stops startup.</summary>
    public static IReadOnlyList<IPAddress> Read(IConfiguration configuration)
    {
        var entries = configuration.GetSection(SectionName).Get<string[]>() ?? [];
        var addresses = new List<IPAddress>(entries.Length);
        foreach (var entry in entries)
        {
            if (!IPAddress.TryParse(entry?.Trim(), out var address))
                throw new InvalidOperationException($"{SectionName} contains an entry that is not an IP address. List the exact addresses of the immediate proxies (no host names or ranges).");
            addresses.Add(address.IsIPv4MappedToIPv6 ? address.MapToIPv4() : address);
        }
        return addresses;
    }

    /// <summary>
    /// Applies the trust list. Both of ASP.NET Core's trust lists are cleared first: its defaults
    /// trust loopback, and an empty pair of lists would make the middleware trust every peer. With no
    /// configured proxy, no forwarded header is processed even if the middleware is added elsewhere
    /// (for example through <c>ASPNETCORE_FORWARDEDHEADERS_ENABLED</c>).
    /// </summary>
    public static void Configure(ForwardedHeadersOptions options, IReadOnlyList<IPAddress> proxies)
    {
        options.KnownProxies.Clear();
        options.KnownIPNetworks.Clear();
        if (proxies.Count == 0)
        {
            options.ForwardedHeaders = ForwardedHeaders.None;
            return;
        }
        options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
        options.ForwardLimit = 1; // Only the immediate, trusted proxy's entry is honoured.
        foreach (var proxy in proxies) options.KnownProxies.Add(proxy);
    }
}
