using System.Net;
using System.Text.Json;
using Shahm.IntegrationTests.Infrastructure;
using Shahm.Modules.Identity.Domain;

namespace Shahm.IntegrationTests;

/// <summary>Team access gate: every route except health needs a configured team token; Auth still applies.</summary>
public sealed class TeamAccessTests : IAsyncLifetime
{
    private static readonly (string Token, string Digest) Alice = ApiClient.NewTeamToken();
    private static readonly (string Token, string Digest) AliceRotated = ApiClient.NewTeamToken();
    private static readonly (string Token, string Digest) Bob = ApiClient.NewTeamToken();

    private readonly ShahmApiFactory _factory = new()
    {
        Overrides = new()
        {
            ["TeamAccess:Enabled"] = "true",
            ["TeamAccess:Members:0:Name"] = "alice",
            ["TeamAccess:Members:0:TokenSha256"] = Alice.Digest,
            ["TeamAccess:Members:1:Name"] = "alice",
            ["TeamAccess:Members:1:TokenSha256"] = AliceRotated.Digest,
            ["TeamAccess:Members:2:Name"] = "bob",
            ["TeamAccess:Members:2:TokenSha256"] = Bob.Digest,
        },
    };

    public ValueTask InitializeAsync() => _factory.InitializeAsync();
    public ValueTask DisposeAsync() => _factory.DisposeAsync();

    private HttpClient RawClient() => _factory.Client(); // No team header (factory.TeamToken is null).

    private static HttpRequestMessage WithTeam(HttpRequestMessage request, string? token)
    {
        if (token is not null) request.Headers.Add(ApiClient.TeamAccessHeader, token);
        return request;
    }

    [Theory]
    [InlineData(null)]
    [InlineData("not-a-configured-token")]
    [InlineData("")]
    public async Task Without_a_valid_team_token_no_route_is_reachable(string? token)
    {
        using var client = RawClient();
        var requests = new Func<HttpRequestMessage>[]
        {
            () => ApiClient.LoginRequest("someone_valid", ApiClient.StrongPassword, ClientTypes.CaptainMobile),
            () => ApiClient.NativeRefresh("anything"),
            () => new HttpRequestMessage(HttpMethod.Get, "/api/v1/auth/me"),
            () => new HttpRequestMessage(HttpMethod.Post, "/api/v1/admin/captains"),
            () => new HttpRequestMessage(HttpMethod.Get, "/openapi/v1.json"),
            () => new HttpRequestMessage(HttpMethod.Get, "/no-such-route"),
        };
        foreach (var make in requests)
        {
            using var request = WithTeam(make(), token);
            using var response = await client.SendAsync(request);
            await response.AssertProblemAsync(HttpStatusCode.Forbidden, "team_access_denied");
        }
    }

    [Fact]
    public async Task Health_endpoints_stay_open_for_the_platform()
    {
        using var client = RawClient();
        foreach (var path in new[] { "/health/live", "/health/ready" })
        {
            using var response = await client.GetAsync(path);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }
    }

    [Fact]
    public async Task A_valid_team_token_does_not_replace_session_and_role_checks()
    {
        var username = ApiClient.NewUsername("cap");
        await _factory.SeedAccountAsync(ShahmRoles.Captain, username);
        using var client = RawClient();

        using var noBearer = await client.SendAsync(WithTeam(new HttpRequestMessage(HttpMethod.Get, "/api/v1/auth/me"), Bob.Token));
        await noBearer.AssertProblemAsync(HttpStatusCode.Unauthorized, "authentication_required");

        using var login = await client.SendAsync(WithTeam(ApiClient.LoginRequest(username, ApiClient.StrongPassword, ClientTypes.CaptainMobile), Bob.Token));
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        var accessToken = JsonDocument.Parse(await login.Content.ReadAsStringAsync()).RootElement.GetProperty("accessToken").GetString()!;

        using var adminRoute = await client.SendAsync(WithTeam(ApiClient.Authorized(HttpMethod.Post, "/api/v1/admin/captains", accessToken, new { }, Guid.NewGuid().ToString()), Bob.Token));
        await adminRoute.AssertProblemAsync(HttpStatusCode.Forbidden, "forbidden");

        // The session alone is not enough either: without the team token the same bearer is refused.
        using var meWithoutTeam = await client.SendAsync(ApiClient.Authorized(HttpMethod.Get, "/api/v1/auth/me", accessToken));
        await meWithoutTeam.AssertProblemAsync(HttpStatusCode.Forbidden, "team_access_denied");
        using var me = await client.SendAsync(WithTeam(ApiClient.Authorized(HttpMethod.Get, "/api/v1/auth/me", accessToken), Bob.Token));
        Assert.Equal(HttpStatusCode.OK, me.StatusCode);
    }

    [Fact]
    public async Task Rotation_accepts_old_and_new_tokens_while_both_digests_are_listed_and_openapi_needs_a_token()
    {
        using var client = RawClient();
        foreach (var token in new[] { Alice.Token, AliceRotated.Token, Bob.Token })
        {
            using var response = await client.SendAsync(WithTeam(new HttpRequestMessage(HttpMethod.Get, "/openapi/v1.json"), token));
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }
        // A digest (rather than the token) presented as the token is refused.
        using var digestAsToken = await client.SendAsync(WithTeam(new HttpRequestMessage(HttpMethod.Get, "/openapi/v1.json"), Alice.Digest));
        await digestAsToken.AssertProblemAsync(HttpStatusCode.Forbidden, "team_access_denied");
    }

    [Fact]
    public async Task The_team_token_never_reaches_the_logs()
    {
        using var client = RawClient();
        using (await client.SendAsync(WithTeam(ApiClient.LoginRequest("ghost_user", "wrong password attempt", ClientTypes.CaptainMobile), Bob.Token))) { }
        using (await client.SendAsync(WithTeam(new HttpRequestMessage(HttpMethod.Get, "/api/v1/auth/me"), "wrong-token-probe-77"))) { }
        var all = string.Join("\n", _factory.Logs);
        Assert.DoesNotContain(Bob.Token, all);
        Assert.DoesNotContain("wrong-token-probe-77", all);
    }
}
