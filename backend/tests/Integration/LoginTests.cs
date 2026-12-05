using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Shahm.IntegrationTests.Infrastructure;
using Shahm.Modules.Identity.Domain;

namespace Shahm.IntegrationTests;

/// <summary>Sign-in: success per client, canonical usernames, uniform denials, lockout and request validation.</summary>
public sealed class LoginTests(ShahmApiFactory factory) : IClassFixture<ShahmApiFactory>
{
    [Fact]
    public async Task Admin_browser_login_sets_hardened_cookie_and_hides_refresh_value()
    {
        var username = ApiClient.NewUsername("adm");
        var userId = await factory.SeedAccountAsync(ShahmRoles.Admin, username);
        using var client = factory.Client();

        using var response = await client.SendAsync(ApiClient.LoginRequest(username, ApiClient.StrongPassword, ClientTypes.AdminWeb, ShahmApiFactory.AdminOrigin));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("no-store", response.Headers.CacheControl?.ToString());
        var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement;
        Assert.False(body.TryGetProperty("refreshToken", out _));
        Assert.Equal("Bearer", body.GetProperty("tokenType").GetString());
        Assert.Equal(ShahmRoles.Admin, body.GetProperty("user").GetProperty("role").GetString());
        Assert.Equal(userId, body.GetProperty("user").GetProperty("userId").GetGuid());
        var cookie = Assert.Single(response.Headers.GetValues("Set-Cookie"));
        Assert.StartsWith("__Host-shahm_refresh=", cookie);
        Assert.Contains("httponly", cookie.ToLowerInvariant());
        Assert.Contains("secure", cookie.ToLowerInvariant());
        Assert.Contains("samesite=strict", cookie.ToLowerInvariant());
        Assert.Contains("path=/", cookie.ToLowerInvariant());
        Assert.DoesNotContain("domain=", cookie.ToLowerInvariant());
        var expires = body.GetProperty("accessTokenExpiresAt").GetDateTimeOffset();
        Assert.Equal(factory.Clock.GetUtcNow().AddMinutes(15), expires);
        Assert.Equal(factory.Clock.GetUtcNow().AddDays(30), body.GetProperty("sessionExpiresAt").GetDateTimeOffset());
    }

    [Fact]
    public async Task Captain_native_login_returns_refresh_in_body_and_no_cookie()
    {
        var username = ApiClient.NewUsername("cap");
        await factory.SeedAccountAsync(ShahmRoles.Captain, username);
        using var client = factory.Client();

        using var response = await client.SendAsync(ApiClient.LoginRequest(username, ApiClient.StrongPassword, ClientTypes.CaptainMobile));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.False(response.Headers.Contains("Set-Cookie"));
        var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement;
        Assert.False(string.IsNullOrEmpty(body.GetProperty("refreshToken").GetString()));
    }

    [Fact]
    public async Task Username_is_trimmed_and_case_insensitive_and_password_is_exact()
    {
        var username = "Mixed_" + Guid.NewGuid().ToString("N")[..8];
        await factory.SeedAccountAsync(ShahmRoles.Merchant, username);
        using var client = factory.Client();

        var signedIn = await client.LoginAsync("  " + username.ToUpperInvariant() + "  ", ApiClient.StrongPassword, ClientTypes.MerchantWeb);
        Assert.Equal(username, signedIn.Body.GetProperty("user").GetProperty("username").GetString());

        using var spaced = await client.SendAsync(ApiClient.LoginRequest(username, " " + ApiClient.StrongPassword, ClientTypes.MerchantWeb, ShahmApiFactory.AdminOrigin));
        await spaced.AssertProblemAsync(HttpStatusCode.Unauthorized, "invalid_credentials");
    }

    [Fact]
    public async Task Phone_shaped_username_accepts_arabic_indic_digits()
    {
        var phone = "079" + Random.Shared.Next(1000000, 9999999);
        await factory.SeedAccountAsync(ShahmRoles.Captain, phone);
        var arabic = string.Concat(phone.Select(c => (char)('٠' + (c - '0'))));
        using var client = factory.Client();

        var signedIn = await client.LoginAsync(arabic, ApiClient.StrongPassword, ClientTypes.CaptainMobile);
        Assert.Equal(phone, signedIn.Body.GetProperty("user").GetProperty("username").GetString());
    }

    [Fact]
    public async Task Unknown_wrong_password_inactive_and_wrong_portal_are_indistinguishable()
    {
        var active = ApiClient.NewUsername("m");
        var inactive = ApiClient.NewUsername("i");
        await factory.SeedAccountAsync(ShahmRoles.Merchant, active);
        await factory.SeedAccountAsync(ShahmRoles.Merchant, inactive, active: false);
        using var client = factory.Client();

        var attempts = new[]
        {
            ApiClient.LoginRequest(ApiClient.NewUsername("nobody"), ApiClient.StrongPassword, ClientTypes.MerchantWeb, ShahmApiFactory.AdminOrigin),
            ApiClient.LoginRequest(active, "wrong password but long enough", ClientTypes.MerchantWeb, ShahmApiFactory.AdminOrigin),
            ApiClient.LoginRequest(inactive, ApiClient.StrongPassword, ClientTypes.MerchantWeb, ShahmApiFactory.AdminOrigin),
            ApiClient.LoginRequest(active, ApiClient.StrongPassword, ClientTypes.AdminWeb, ShahmApiFactory.AdminOrigin),
        };
        var shapes = new List<string>();
        foreach (var attempt in attempts)
        {
            using var response = await client.SendAsync(attempt);
            var problem = await response.AssertProblemAsync(HttpStatusCode.Unauthorized, "invalid_credentials");
            Assert.False(response.Headers.Contains("Set-Cookie"));
            shapes.Add(string.Join("|", problem.EnumerateObject().Where(p => p.Name != "traceId").Select(p => p.Name + "=" + p.Value)));
        }
        Assert.Single(shapes.Distinct());
    }

    [Fact]
    public async Task Repeated_failures_lock_the_account_and_correct_password_is_then_denied()
    {
        var username = ApiClient.NewUsername("lock");
        await factory.SeedAccountAsync(ShahmRoles.Merchant, username);
        using var client = factory.Client();

        for (var i = 0; i < 5; i++)
        {
            using var wrong = await client.SendAsync(ApiClient.LoginRequest(username, "definitely not the password", ClientTypes.MerchantWeb, ShahmApiFactory.AdminOrigin));
            await wrong.AssertProblemAsync(HttpStatusCode.Unauthorized, "invalid_credentials");
        }
        using var locked = await client.SendAsync(ApiClient.LoginRequest(username, ApiClient.StrongPassword, ClientTypes.MerchantWeb, ShahmApiFactory.AdminOrigin));
        await locked.AssertProblemAsync(HttpStatusCode.Unauthorized, "invalid_credentials");
    }

    [Theory]
    [InlineData("abc", "username_length")]
    [InlineData("has-hyphen", "username_characters")]
    [InlineData("عربي_name", "username_characters")]
    [InlineData("", "username_required")]
    public async Task Invalid_username_syntax_is_a_validation_error(string username, string fieldCode)
    {
        using var client = factory.Client();
        using var response = await client.SendAsync(ApiClient.LoginRequest(username, ApiClient.StrongPassword, ClientTypes.CaptainMobile));
        var problem = await response.AssertProblemAsync(HttpStatusCode.BadRequest, "validation_failed");
        Assert.Equal(fieldCode, problem.GetProperty("errors").GetProperty("username")[0].GetString());
    }

    [Fact]
    public async Task Missing_password_and_unknown_client_type_report_field_codes()
    {
        using var client = factory.Client();
        using var response = await client.PostAsJsonAsync("/api/v1/auth/login", new { username = "valid_name", clientType = "desktop" });
        var problem = await response.AssertProblemAsync(HttpStatusCode.BadRequest, "validation_failed");
        Assert.Equal("password_required", problem.GetProperty("errors").GetProperty("password")[0].GetString());
        Assert.Equal("client_type_invalid", problem.GetProperty("errors").GetProperty("clientType")[0].GetString());
    }

    [Fact]
    public async Task Malformed_json_wrong_type_media_type_and_oversized_bodies_are_rejected()
    {
        using var client = factory.Client();
        using var malformed = await client.PostAsync("/api/v1/auth/login", new StringContent("{\"username\":", Encoding.UTF8, "application/json"));
        await malformed.AssertProblemAsync(HttpStatusCode.BadRequest, "invalid_request");

        using var wrongType = await client.PostAsync("/api/v1/auth/login", new StringContent("{\"username\":5,\"password\":\"x\",\"clientType\":\"admin_web\"}", Encoding.UTF8, "application/json"));
        await wrongType.AssertProblemAsync(HttpStatusCode.BadRequest, "invalid_request");

        using var form = await client.PostAsync("/api/v1/auth/login", new StringContent("username=a", Encoding.UTF8, "application/x-www-form-urlencoded"));
        await form.AssertProblemAsync(HttpStatusCode.UnsupportedMediaType, "unsupported_media_type");

        var huge = JsonSerializer.Serialize(new { username = "valid_name", password = new string('x', 20_000), clientType = "captain_mobile" });
        using var large = await client.PostAsync("/api/v1/auth/login", new StringContent(huge, Encoding.UTF8, "application/json"));
        await large.AssertProblemAsync(HttpStatusCode.RequestEntityTooLarge, "payload_too_large");
    }

    [Fact]
    public async Task Browser_login_requires_allowed_origin_and_native_login_rejects_origin()
    {
        var username = ApiClient.NewUsername("o");
        await factory.SeedAccountAsync(ShahmRoles.Admin, username);
        using var client = factory.Client();

        using var noOrigin = await client.SendAsync(ApiClient.LoginRequest(username, ApiClient.StrongPassword, ClientTypes.AdminWeb));
        await noOrigin.AssertProblemAsync(HttpStatusCode.Forbidden, "csrf_failed");
        using var foreign = await client.SendAsync(ApiClient.LoginRequest(username, ApiClient.StrongPassword, ClientTypes.AdminWeb, "https://evil.example"));
        await foreign.AssertProblemAsync(HttpStatusCode.Forbidden, "csrf_failed");
        using var nativeWithOrigin = await client.SendAsync(ApiClient.LoginRequest(username, ApiClient.StrongPassword, ClientTypes.CaptainMobile, ShahmApiFactory.AdminOrigin));
        await nativeWithOrigin.AssertProblemAsync(HttpStatusCode.BadRequest, "invalid_request");
    }

    [Fact]
    public async Task Failed_and_successful_attempts_are_audited_without_secrets()
    {
        var username = ApiClient.NewUsername("aud");
        var userId = await factory.SeedAccountAsync(ShahmRoles.Merchant, username);
        using var client = factory.Client();
        const string wrong = "audit-check wrong secret 4471";
        using (await client.SendAsync(ApiClient.LoginRequest(username, wrong, ClientTypes.MerchantWeb, ShahmApiFactory.AdminOrigin))) { }
        await client.LoginAsync(username, ApiClient.StrongPassword, ClientTypes.MerchantWeb);

        var rows = await factory.WithDbAsync(async db =>
            await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.ToListAsync(
                db.Set<Shahm.Platform.Audit.AuditEvent>().Where(e => e.SubjectUserId == userId).OrderBy(e => e.OccurredAt)));
        Assert.Contains(rows, r => r.EventType == "auth.login_failed" && r.Reason == "wrong_password");
        Assert.Contains(rows, r => r.EventType == "auth.login_succeeded");
        Assert.DoesNotContain(rows, r => (r.Reason + r.Changes).Contains("secret", StringComparison.OrdinalIgnoreCase));
    }
}
