using Microsoft.Extensions.Options;

namespace Shahm.Modules.Identity.Security;

/// <summary>
/// Origin and CSRF checks for browser portals and the refresh cookie. A browser sign-in must come
/// from an allow-listed Origin; a cookie-backed refresh additionally needs the custom CSRF header,
/// which a cross-site form cannot send without a CORS preflight.
/// </summary>
public sealed class BrowserRequestGuard(IOptions<AuthOptions> options)
{
    private BrowserOptions Browser => options.Value.Browser;

    public bool HasOrigin(HttpContext http) => http.Request.Headers.Origin.Count > 0;

    public bool IsAllowedOrigin(HttpContext http)
    {
        var origins = http.Request.Headers.Origin;
        return origins.Count == 1 && Browser.AllowedOrigins.Contains(origins[0], StringComparer.Ordinal);
    }

    public bool PassesCsrf(HttpContext http) =>
        IsAllowedOrigin(http) && http.Request.Headers[Browser.CsrfHeaderName] is { Count: 1 } v && v[0] == "1";

    public string? ReadRefreshCookie(HttpContext http) =>
        http.Request.Cookies.TryGetValue(Browser.RefreshCookieName, out var value) ? value : null;

    public bool HasRefreshCookie(HttpContext http) => http.Request.Cookies.ContainsKey(Browser.RefreshCookieName);

    /// <summary>HTTP-only, Secure, host-only cookie that ends with the session.</summary>
    public void SetRefreshCookie(HttpContext http, string value, DateTimeOffset expiresAt) =>
        http.Response.Cookies.Append(Browser.RefreshCookieName, value, CookieOptions(expiresAt));

    public void ClearRefreshCookie(HttpContext http) =>
        http.Response.Cookies.Delete(Browser.RefreshCookieName, CookieOptions(DateTimeOffset.UnixEpoch));

    private CookieOptions CookieOptions(DateTimeOffset expiresAt) => new()
    {
        HttpOnly = true,
        Secure = true,
        Path = "/",
        SameSite = Browser.SameSite == "Lax" ? SameSiteMode.Lax : SameSiteMode.Strict,
        Expires = expiresAt,
        IsEssential = true,
    };
}
