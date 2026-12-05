using System.Net;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Shahm.IntegrationTests.Infrastructure;
using Shahm.Modules.Identity.Domain;

namespace Shahm.IntegrationTests;

/// <summary>Access-token validation, live session checks, logout, refresh rotation and reuse detection.</summary>
public sealed class SessionTests(ShahmApiFactory factory) : IClassFixture<ShahmApiFactory>
{
    private async Task<(SignedIn Session, Guid UserId, string Username)> CaptainAsync()
    {
        var username = ApiClient.NewUsername("cap");
        var id = await factory.SeedAccountAsync(ShahmRoles.Captain, username);
        using var client = factory.Client();
        return (await client.LoginAsync(username, ApiClient.StrongPassword, ClientTypes.CaptainMobile), id, username);
    }

    private async Task<HttpResponseMessage> MeAsync(string accessToken)
    {
        using var client = factory.Client();
        return await client.SendAsync(ApiClient.Authorized(HttpMethod.Get, "/api/v1/auth/me", accessToken));
    }

    [Fact]
    public async Task Me_returns_safe_profile_without_secrets()
    {
        var (session, userId, username) = await CaptainAsync();
        using var response = await MeAsync(session.AccessToken);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement;
        Assert.Equal(userId, body.GetProperty("userId").GetGuid());
        Assert.Equal(username, body.GetProperty("username").GetString());
        Assert.Equal("captain_mobile", body.GetProperty("clientType").GetString());
        var names = body.EnumerateObject().Select(p => p.Name).ToList();
        Assert.DoesNotContain(names, n => n.Contains("password", StringComparison.OrdinalIgnoreCase) || n.Contains("token", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task Missing_and_malformed_tokens_get_distinct_safe_challenges()
    {
        using var client = factory.Client();
        using var missing = await client.GetAsync("/api/v1/auth/me");
        await missing.AssertProblemAsync(HttpStatusCode.Unauthorized, "authentication_required");
        Assert.Equal("Bearer", missing.Headers.WwwAuthenticate.ToString());

        using var garbage = await MeAsync("not.a.jwt");
        await garbage.AssertProblemAsync(HttpStatusCode.Unauthorized, "invalid_session");
        Assert.StartsWith("Bearer error=\"invalid_token\"", garbage.Headers.WwwAuthenticate.ToString());
    }

    [Theory]
    [InlineData("issuer")]
    [InlineData("audience")]
    [InlineData("signature")]
    [InlineData("none")]
    public async Task Forged_tokens_are_rejected(string defect)
    {
        var (session, userId, _) = await CaptainAsync();
        var sid = new JsonWebToken(session.AccessToken).GetClaim("sid").Value;
        var key = defect == "signature" ? RandomNumberGenerator.GetBytes(32) : Convert.FromBase64String(factory.SigningKey);
        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = defect == "issuer" ? "someone-else" : "shahm-api",
            Audience = defect == "audience" ? "other-clients" : "shahm-clients",
            IssuedAt = factory.Clock.GetUtcNow().UtcDateTime,
            NotBefore = factory.Clock.GetUtcNow().UtcDateTime,
            Expires = factory.Clock.GetUtcNow().AddMinutes(10).UtcDateTime,
            Subject = new ClaimsIdentity([new Claim("sub", userId.ToString()), new Claim("sid", sid), new Claim("role", "Captain")]),
            SigningCredentials = defect == "none" ? null : new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256),
        };
        var token = new JsonWebTokenHandler().CreateToken(descriptor);

        using var response = await MeAsync(token);
        await response.AssertProblemAsync(HttpStatusCode.Unauthorized, "invalid_session");
    }

    [Fact]
    public async Task Role_claim_is_checked_against_the_database()
    {
        var (session, userId, _) = await CaptainAsync();
        var sid = new JsonWebToken(session.AccessToken).GetClaim("sid").Value;
        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = "shahm-api",
            Audience = "shahm-clients",
            Expires = factory.Clock.GetUtcNow().AddMinutes(10).UtcDateTime,
            IssuedAt = factory.Clock.GetUtcNow().UtcDateTime,
            NotBefore = factory.Clock.GetUtcNow().UtcDateTime,
            Subject = new ClaimsIdentity([new Claim("sub", userId.ToString()), new Claim("sid", sid), new Claim("role", "Admin")]),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(Convert.FromBase64String(factory.SigningKey)), SecurityAlgorithms.HmacSha256),
        });
        using var response = await MeAsync(token);
        await response.AssertProblemAsync(HttpStatusCode.Unauthorized, "invalid_session");
    }

    [Fact]
    public async Task Browser_logout_revokes_access_and_refresh_clears_the_cookie_and_other_sessions_stay()
    {
        var username = ApiClient.NewUsername("mer");
        await factory.SeedAccountAsync(ShahmRoles.Merchant, username);
        using var client = factory.Client();
        var first = await client.LoginAsync(username, ApiClient.StrongPassword, ClientTypes.MerchantWeb);
        var second = await client.LoginAsync(username, ApiClient.StrongPassword, ClientTypes.MerchantWeb);

        using var logout = await client.SendAsync(ApiClient.BrowserLogout(first.AccessToken, first.RefreshCookie));
        Assert.Equal(HttpStatusCode.OK, logout.StatusCode);
        Assert.Equal("no-store", logout.Headers.CacheControl?.ToString());
        var cleared = Assert.Single(logout.Headers.GetValues("Set-Cookie"));
        Assert.StartsWith("__Host-shahm_refresh=;", cleared);
        Assert.Contains("expires=thu, 01 jan 1970", cleared.ToLowerInvariant());
        Assert.Contains("secure", cleared.ToLowerInvariant());
        Assert.Contains("path=/", cleared.ToLowerInvariant());

        using var afterLogout = await MeAsync(first.AccessToken);
        await afterLogout.AssertProblemAsync(HttpStatusCode.Unauthorized, "invalid_session");
        using var refreshAfter = await client.SendAsync(ApiClient.BrowserRefresh(first.RefreshCookie!));
        await refreshAfter.AssertProblemAsync(HttpStatusCode.Unauthorized, "invalid_refresh_token");
        using var other = await MeAsync(second.AccessToken);
        Assert.Equal(HttpStatusCode.OK, other.StatusCode);

        using var repeat = await client.SendAsync(ApiClient.BrowserLogout(first.AccessToken, first.RefreshCookie));
        await repeat.AssertProblemAsync(HttpStatusCode.Unauthorized, "invalid_session");
    }

    [Theory]
    [InlineData("missing_csrf")]
    [InlineData("foreign_origin")]
    [InlineData("missing_origin")]
    public async Task Browser_logout_without_the_csrf_contract_is_rejected_and_changes_nothing(string variant)
    {
        var username = ApiClient.NewUsername("lo");
        await factory.SeedAccountAsync(ShahmRoles.Admin, username);
        using var client = factory.Client();
        var session = await client.LoginAsync(username, ApiClient.StrongPassword, ClientTypes.AdminWeb);

        using var request = variant switch
        {
            "missing_csrf" => ApiClient.BrowserLogout(session.AccessToken, session.RefreshCookie, csrf: false),
            "foreign_origin" => ApiClient.BrowserLogout(session.AccessToken, session.RefreshCookie, origin: "https://evil.example"),
            _ => ApiClient.BrowserLogout(session.AccessToken, session.RefreshCookie, origin: null),
        };
        using var rejected = await client.SendAsync(request);
        await rejected.AssertProblemAsync(HttpStatusCode.Forbidden, "csrf_failed");
        Assert.False(rejected.Headers.Contains("Set-Cookie"));

        // The session and its refresh credential are still usable.
        using var me = await MeAsync(session.AccessToken);
        Assert.Equal(HttpStatusCode.OK, me.StatusCode);
        using var refresh = await client.SendAsync(ApiClient.BrowserRefresh(session.RefreshCookie!));
        Assert.Equal(HttpStatusCode.OK, refresh.StatusCode);
        Assert.Equal(0, await factory.WithDbAsync(db => db.Set<UserSession>().CountAsync(s => s.UserId == session.UserId && s.RevokedAt != null)));
    }

    [Fact]
    public async Task Native_logout_uses_the_bearer_token_only_and_revokes_the_refresh_token()
    {
        var username = ApiClient.NewUsername("nl");
        await factory.SeedAccountAsync(ShahmRoles.Captain, username);
        using var client = factory.Client();
        var session = await client.LoginAsync(username, ApiClient.StrongPassword, ClientTypes.CaptainMobile);

        // A native request carrying an Origin breaks the native transport contract and changes nothing.
        using var withOrigin = ApiClient.NativeLogout(session.AccessToken);
        withOrigin.Headers.Add("Origin", ShahmApiFactory.AdminOrigin);
        using var wrongTransport = await client.SendAsync(withOrigin);
        await wrongTransport.AssertProblemAsync(HttpStatusCode.BadRequest, "invalid_request");
        using var stillValid = await MeAsync(session.AccessToken);
        Assert.Equal(HttpStatusCode.OK, stillValid.StatusCode);

        using var logout = await client.SendAsync(ApiClient.NativeLogout(session.AccessToken));
        Assert.Equal(HttpStatusCode.OK, logout.StatusCode);
        Assert.False(logout.Headers.Contains("Set-Cookie"));
        using var afterLogout = await MeAsync(session.AccessToken);
        await afterLogout.AssertProblemAsync(HttpStatusCode.Unauthorized, "invalid_session");
        using var refreshAfter = await client.SendAsync(ApiClient.NativeRefresh(session.RefreshToken!));
        await refreshAfter.AssertProblemAsync(HttpStatusCode.Unauthorized, "invalid_refresh_token");
    }

    [Fact]
    public async Task New_captain_sign_in_replaces_the_previous_device_session()
    {
        var username = ApiClient.NewUsername("dev");
        var userId = await factory.SeedAccountAsync(ShahmRoles.Captain, username);
        using var client = factory.Client();
        var phoneA = await client.LoginAsync(username, ApiClient.StrongPassword, ClientTypes.CaptainMobile);
        var phoneB = await client.LoginAsync(username, ApiClient.StrongPassword, ClientTypes.CaptainMobile);

        using var oldAccess = await MeAsync(phoneA.AccessToken);
        await oldAccess.AssertProblemAsync(HttpStatusCode.Unauthorized, "invalid_session");
        using var oldRefresh = await client.SendAsync(ApiClient.NativeRefresh(phoneA.RefreshToken!));
        await oldRefresh.AssertProblemAsync(HttpStatusCode.Unauthorized, "invalid_refresh_token");
        using var current = await MeAsync(phoneB.AccessToken);
        Assert.Equal(HttpStatusCode.OK, current.StatusCode);

        var open = await factory.WithDbAsync(db => db.Set<UserSession>().CountAsync(s => s.UserId == userId && s.RevokedAt == null));
        Assert.Equal(1, open);
        var reason = await factory.WithDbAsync(db => db.Set<UserSession>().Where(s => s.UserId == userId && s.RevokedAt != null).Select(s => s.RevocationReason).SingleAsync());
        Assert.Equal("replaced_by_new_sign_in", reason);
    }

    [Fact]
    public async Task Database_rejects_a_second_unrevoked_captain_device_session()
    {
        var userId = await factory.SeedAccountAsync(ShahmRoles.Captain, ApiClient.NewUsername("inv"));
        var now = factory.Clock.GetUtcNow();
        var error = await Assert.ThrowsAsync<DbUpdateException>(() => factory.WithDbAsync(async db =>
        {
            db.Set<UserSession>().AddRange(
                new UserSession { Id = Guid.NewGuid(), UserId = userId, ClientType = "captain_mobile", CreatedAt = now, ExpiresAt = now.AddDays(1) },
                new UserSession { Id = Guid.NewGuid(), UserId = userId, ClientType = "captain_mobile", CreatedAt = now, ExpiresAt = now.AddDays(1) });
            return await db.SaveChangesAsync();
        }));
        Assert.Contains("uq_captain_unrevoked_mobile_session", error.InnerException!.Message);
    }

    [Fact]
    public async Task Native_refresh_rotates_and_reuse_revokes_the_whole_family()
    {
        var (session, userId, _) = await CaptainAsync();
        using var client = factory.Client();

        using var rotated = await client.SendAsync(ApiClient.NativeRefresh(session.RefreshToken!));
        Assert.Equal(HttpStatusCode.OK, rotated.StatusCode);
        var body = JsonDocument.Parse(await rotated.Content.ReadAsStringAsync()).RootElement;
        var next = body.GetProperty("refreshToken").GetString()!;
        var nextAccess = body.GetProperty("accessToken").GetString()!;
        Assert.NotEqual(session.RefreshToken, next);
        Assert.Equal(session.Body.GetProperty("sessionExpiresAt").GetDateTimeOffset(), body.GetProperty("sessionExpiresAt").GetDateTimeOffset());

        using var reuse = await client.SendAsync(ApiClient.NativeRefresh(session.RefreshToken!));
        await reuse.AssertProblemAsync(HttpStatusCode.Unauthorized, "invalid_refresh_token");

        using var nextAfterReuse = await client.SendAsync(ApiClient.NativeRefresh(next));
        await nextAfterReuse.AssertProblemAsync(HttpStatusCode.Unauthorized, "invalid_refresh_token");
        using var accessAfterReuse = await MeAsync(nextAccess);
        await accessAfterReuse.AssertProblemAsync(HttpStatusCode.Unauthorized, "invalid_session");

        var audit = await factory.WithDbAsync(db => db.Set<Shahm.Platform.Audit.AuditEvent>()
            .CountAsync(e => e.SubjectUserId == userId && e.EventType == "auth.refresh_reuse_detected"));
        Assert.Equal(1, audit);
        var hashes = await factory.WithDbAsync(db => db.Set<RefreshToken>().Select(t => t.TokenHash).ToListAsync());
        Assert.DoesNotContain(session.RefreshToken, hashes);
    }

    [Fact]
    public async Task Simultaneous_refresh_of_one_token_lets_one_win_and_then_revokes_the_family()
    {
        var (session, _, _) = await CaptainAsync();
        using var client = factory.Client();
        var responses = await Task.WhenAll(Enumerable.Range(0, 2).Select(_ => client.SendAsync(ApiClient.NativeRefresh(session.RefreshToken!))));
        try
        {
            Assert.Single(responses, r => r.StatusCode == HttpStatusCode.OK);
            var loser = Assert.Single(responses, r => r.StatusCode == HttpStatusCode.Unauthorized);
            await loser.AssertProblemAsync(HttpStatusCode.Unauthorized, "invalid_refresh_token");
            var winner = JsonDocument.Parse(await responses.Single(r => r.StatusCode == HttpStatusCode.OK).Content.ReadAsStringAsync()).RootElement;
            using var winnerNext = await client.SendAsync(ApiClient.NativeRefresh(winner.GetProperty("refreshToken").GetString()!));
            await winnerNext.AssertProblemAsync(HttpStatusCode.Unauthorized, "invalid_refresh_token");
        }
        finally
        {
            foreach (var r in responses) r.Dispose();
        }
    }

    [Fact]
    public async Task Browser_refresh_needs_cookie_origin_and_csrf_header_and_rejects_ambiguity()
    {
        var username = ApiClient.NewUsername("adm");
        await factory.SeedAccountAsync(ShahmRoles.Admin, username);
        using var client = factory.Client();
        var session = await client.LoginAsync(username, ApiClient.StrongPassword, ClientTypes.AdminWeb);

        using var noCsrf = await client.SendAsync(ApiClient.BrowserRefresh(session.RefreshCookie!, csrf: false));
        await noCsrf.AssertProblemAsync(HttpStatusCode.Forbidden, "csrf_failed");
        using var foreign = await client.SendAsync(ApiClient.BrowserRefresh(session.RefreshCookie!, origin: "https://evil.example"));
        await foreign.AssertProblemAsync(HttpStatusCode.Forbidden, "csrf_failed");

        var ambiguous = ApiClient.BrowserRefresh(session.RefreshCookie!);
        ambiguous.Content = System.Net.Http.Json.JsonContent.Create(new { refreshToken = session.RefreshCookie });
        using var both = await client.SendAsync(ambiguous);
        await both.AssertProblemAsync(HttpStatusCode.BadRequest, "invalid_request");

        using var wrongChannel = await client.SendAsync(ApiClient.NativeRefresh(session.RefreshCookie!));
        await wrongChannel.AssertProblemAsync(HttpStatusCode.Unauthorized, "invalid_refresh_token");

        // The wrong-channel attempt did not consume the token: the browser can still rotate it.
        using var ok = await client.SendAsync(ApiClient.BrowserRefresh(session.RefreshCookie!));
        Assert.Equal(HttpStatusCode.OK, ok.StatusCode);
        var next = ApiClient.RefreshCookieValue(ok);
        Assert.False(string.IsNullOrEmpty(next));
        Assert.NotEqual(session.RefreshCookie, next);
        var body = JsonDocument.Parse(await ok.Content.ReadAsStringAsync()).RootElement;
        Assert.False(body.TryGetProperty("refreshToken", out _));
    }

    [Fact]
    public async Task Unknown_malformed_and_empty_refresh_credentials_are_rejected()
    {
        using var client = factory.Client();
        using var unknown = await client.SendAsync(ApiClient.NativeRefresh("AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA"));
        await unknown.AssertProblemAsync(HttpStatusCode.Unauthorized, "invalid_refresh_token");
        using var malformed = await client.SendAsync(ApiClient.NativeRefresh("bad token with spaces"));
        await malformed.AssertProblemAsync(HttpStatusCode.Unauthorized, "invalid_refresh_token");
        using var empty = await client.PostAsync("/api/v1/auth/refresh", null);
        await empty.AssertProblemAsync(HttpStatusCode.Unauthorized, "invalid_refresh_token");
        using var badJson = await client.PostAsync("/api/v1/auth/refresh", new StringContent("{", Encoding.UTF8, "application/json"));
        await badJson.AssertProblemAsync(HttpStatusCode.BadRequest, "invalid_request");
    }
}

/// <summary>Clock-dependent behavior gets its own database and clock so other tests are unaffected.</summary>
public sealed class SessionExpiryTests : IAsyncLifetime
{
    private readonly ShahmApiFactory _factory = new();
    public ValueTask InitializeAsync() => _factory.InitializeAsync();
    public ValueTask DisposeAsync() => _factory.DisposeAsync();

    [Fact]
    public async Task Access_token_expires_after_15_minutes_and_session_ends_at_a_fixed_time()
    {
        var username = ApiClient.NewUsername("exp");
        await _factory.SeedAccountAsync(ShahmRoles.Captain, username);
        using var client = _factory.Client();
        var session = await client.LoginAsync(username, ApiClient.StrongPassword, ClientTypes.CaptainMobile);
        var sessionEnd = session.Body.GetProperty("sessionExpiresAt").GetDateTimeOffset();

        _factory.Clock.Advance(TimeSpan.FromMinutes(15) + TimeSpan.FromSeconds(31)); // Beyond lifetime + 30 s skew.
        using var expired = await client.SendAsync(ApiClient.Authorized(HttpMethod.Get, "/api/v1/auth/me", session.AccessToken));
        await expired.AssertProblemAsync(HttpStatusCode.Unauthorized, "invalid_session");

        // Rotation shortly before the fixed end keeps the same end.
        _factory.Clock.SetUtcNow(sessionEnd.AddSeconds(-1));
        using var late = await client.SendAsync(ApiClient.NativeRefresh(session.RefreshToken!));
        Assert.Equal(HttpStatusCode.OK, late.StatusCode);
        var body = JsonDocument.Parse(await late.Content.ReadAsStringAsync()).RootElement;
        Assert.Equal(sessionEnd, body.GetProperty("sessionExpiresAt").GetDateTimeOffset());

        // At exactly the end the session is over, for refresh and for access.
        _factory.Clock.SetUtcNow(sessionEnd);
        using var atEnd = await client.SendAsync(ApiClient.NativeRefresh(body.GetProperty("refreshToken").GetString()!));
        await atEnd.AssertProblemAsync(HttpStatusCode.Unauthorized, "invalid_refresh_token");
        using var accessAtEnd = await client.SendAsync(ApiClient.Authorized(HttpMethod.Get, "/api/v1/auth/me", body.GetProperty("accessToken").GetString()!));
        await accessAtEnd.AssertProblemAsync(HttpStatusCode.Unauthorized, "invalid_session");
    }
}
