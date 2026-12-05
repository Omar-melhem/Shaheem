using Microsoft.EntityFrameworkCore.Diagnostics;
using System.Net;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using Shahm.Modules.Accounts.Features.CreateCaptain;
using Shahm.Modules.Finance.Contracts;
using Shahm.Modules.Finance.Infrastructure;
using Shahm.Modules.Identity.Contracts;
using Shahm.Modules.Identity.Domain;
using Shahm.Modules.Identity.Features.AdminAccounts;
using Shahm.Modules.Identity.Features.Sessions;
using Shahm.Modules.Identity.Infrastructure;
using Shahm.Modules.Identity.Security;
using Shahm.Modules.Orders.Contracts;
using Shahm.Modules.Orders.Infrastructure;
using Shahm.Modules.Tracking.Contracts;
using Shahm.Modules.Tracking.Infrastructure;
using Shahm.Platform.Audit;
using Shahm.Platform.Idempotency;
using Shahm.Platform.Persistence;
using Shahm.Platform.Problems;

namespace Shahm.Platform.Hosting;

/// <summary>Composition root: service registration and the HTTP pipeline. Migrations never run here.</summary>
public static class ShahmApplication
{
    public const string BrowserCorsPolicy = "browser-portals";

    /// <summary>Database, Identity and module services shared by the API and the operator commands.</summary>
    public static IServiceCollection AddShahmCore(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Shahm");
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("ConnectionStrings:Shahm is not configured (use user secrets or the deployment secret store).");

        services.AddSingleton(TimeProvider.System);
        // Identity's email/phone columns are deliberately ignored (no email or phone sign-in in V1),
        // so EF's "mapped then ignored" model warning is expected and suppressed.
        services.AddDbContext<ShahmDbContext>(o => o
            .UseNpgsql(connectionString, n => n.MigrationsHistoryTable("__ef_migrations_history", "system"))
            .UseSnakeCaseNamingConvention()
            .ConfigureWarnings(w => w.Ignore(CoreEventId.MappedPropertyIgnoredWarning)));

        // Our normalizer must be registered before AddIdentityCore (which only TryAdds the default).
        services.AddSingleton<ILookupNormalizer, ShahmLookupNormalizer>();
        services.AddIdentityCore<ShahmUser>(o =>
            {
                o.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789_.";
                o.User.RequireUniqueEmail = false;
                // Password rules live in PasswordPolicy (create/reset only); Identity only hashes.
                o.Password.RequiredLength = 1;
                o.Password.RequireDigit = false;
                o.Password.RequireLowercase = false;
                o.Password.RequireUppercase = false;
                o.Password.RequireNonAlphanumeric = false;
                o.Password.RequiredUniqueChars = 1;
                o.Lockout.AllowedForNewUsers = true;
                o.Stores.SchemaVersion = IdentitySchemaVersions.Version1;
            })
            .AddRoles<ShahmRole>()
            .AddEntityFrameworkStores<ShahmDbContext>();
        services.AddOptions<IdentityOptions>().Configure<IOptions<AuthOptions>>((identity, auth) =>
        {
            identity.Lockout.MaxFailedAccessAttempts = auth.Value.Lockout.MaxFailedAttempts;
            identity.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(auth.Value.Lockout.LockoutMinutes);
        });

        services.AddOptions<AuthOptions>().Bind(configuration.GetSection(AuthOptions.Section));
        services.AddScoped<IAccountProvisioning, AccountProvisioning>();
        services.AddScoped<ICaptainWalletProvisioner, CaptainWalletProvisioner>();
        services.AddScoped<ICaptainAvailabilityProvisioner, CaptainAvailabilityProvisioner>();
        services.AddScoped<ICaptainActiveDeliveryReader, OrdersNotYetStoredActiveDeliveryReader>();
        services.AddScoped<AuditWriter>();
        services.AddScoped<SessionStore>();
        services.AddScoped<ProfileReader>();
        return services;
    }

    public static WebApplicationBuilder AddShahmApi(this WebApplicationBuilder builder)
    {
        var services = builder.Services;
        services.AddShahmCore(builder.Configuration);
        services.AddSingleton<IValidateOptions<AuthOptions>, AuthOptionsValidator>();
        services.AddOptions<AuthOptions>().ValidateOnStart();
        var auth = builder.Configuration.GetSection(AuthOptions.Section).Get<AuthOptions>() ?? new AuthOptions();

        services.AddSingleton<PasswordPolicy>();
        services.AddSingleton<AccessTokenIssuer>();
        services.AddSingleton<BrowserRequestGuard>();
        services.AddSingleton<LoginThrottle>();
        services.AddSingleton<DummyPasswordHash>();
        services.AddSingleton<CommandFingerprint>();
        services.AddScoped<IdempotentCommandRunner>();
        services.AddScoped<LoginHandler>();
        services.AddScoped<RefreshHandler>();

        services.AddProblemDetails();
        services.AddExceptionHandler<ShahmExceptionHandler>();
        services.Configure<RouteHandlerOptions>(o => o.ThrowOnBadRequest = true);

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
        services.AddSingleton<IConfigureOptions<JwtBearerOptions>, SessionAuthentication.ConfigureJwt>();
        services.AddAuthorizationBuilder()
            .AddPolicy(ShahmRoles.Admin, p => p.RequireAuthenticatedUser().RequireRole(ShahmRoles.Admin));

        services.AddCors(o => o.AddPolicy(BrowserCorsPolicy, p => p
            .WithOrigins(auth.Browser.AllowedOrigins)
            .AllowCredentials()
            .WithMethods("GET", "POST", "PUT", "PATCH", "DELETE")
            .WithHeaders("Content-Type", "Authorization", IdempotentCommandRunner.HeaderName, auth.Browser.CsrfHeaderName)
            .WithExposedHeaders("Retry-After", IdempotentCommandRunner.ReplayHeaderName, "Location")));

        services.AddRateLimiter(o =>
        {
            var limits = auth.RateLimits;
            o.AddPolicy(SessionEndpoints.LoginRateLimit, http => PerAddress(http, limits.LoginPerIpPermits, limits.WindowSeconds));
            o.AddPolicy(SessionEndpoints.RefreshRateLimit, http => PerAddress(http, limits.RefreshPerIpPermits, limits.WindowSeconds));
            o.OnRejected = async (ctx, _) =>
            {
                if (ctx.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retry))
                    ctx.HttpContext.Response.Headers.RetryAfter = ((int)Math.Ceiling(retry.TotalSeconds)).ToString();
                await ApiProblems.WriteAsync(ctx.HttpContext, ApiProblems.RateLimited);
            };
        });

        // Only explicitly configured immediate proxies may set the client address or scheme
        // (Network:TrustedProxies). With none configured, forwarded headers are not processed.
        var trustedProxies = TrustedProxies.Read(builder.Configuration);
        services.Configure<ForwardedHeadersOptions>(o => TrustedProxies.Configure(o, trustedProxies));

        services.AddHealthChecks().AddCheck<PostgresHealthCheck>("postgresql", HealthStatus.Unhealthy, ["ready"]);
        services.AddOpenApi(o => o.AddDocumentTransformer<OpenApiErrorMatrix>().AddOperationTransformer<OpenApiOperationErrorCodes>());
        return builder;
    }

    public static WebApplication UseShahmApi(this WebApplication app)
    {
        // First in the pipeline, so trusted client address and scheme reach HSTS/HTTPS handling,
        // CORS, rate limiting and authentication alike. Not added at all without trusted proxies.
        if (TrustedProxies.Read(app.Configuration).Count > 0) app.UseForwardedHeaders();
        app.UseExceptionHandler();
        app.UseStatusCodePages(StatusCodeProblems.WriteAsync);
        if (!app.Environment.IsDevelopment() && !app.Environment.IsEnvironment("Testing")) app.UseHsts();
        app.UseRouting();
        app.UseMiddleware<BodyLimitMiddleware>();
        app.UseCors(BrowserCorsPolicy);
        app.UseRateLimiter();
        app.UseAuthentication();
        app.UseAuthorization();

        app.MapHealthChecks("/health/live", new() { Predicate = _ => false }).AllowAnonymous();
        app.MapHealthChecks("/health/ready", new() { Predicate = c => c.Tags.Contains("ready") }).AllowAnonymous();
        if (app.Environment.IsDevelopment() || app.Environment.IsEnvironment("Testing"))
            app.MapOpenApi("/openapi/{documentName}.json").AllowAnonymous();

        // Deny by default: every API route needs an authenticated session unless it opts out
        // (login and refresh). Unknown routes still answer 404.
        var api = app.MapGroup("/api/v1").RequireAuthorization();
        SessionEndpoints.Map(api);

        var admin = api.MapGroup("/admin").RequireAuthorization(ShahmRoles.Admin);
        AdminAccountEndpoints.Map(admin);
        if (app.Services.GetRequiredService<IOptions<AuthOptions>>().Value.AccountProvisioningEnabled)
            CreateCaptainEndpoint.Map(admin);
        // POST /api/v1/admin/merchants stays unmapped: it needs the Catalogue slice
        // (reference.merchant_categories, governorates, areas) and merchant pickup storage.
        return app;
    }

    private static RateLimitPartition<string> PerAddress(HttpContext http, int permits, int windowSeconds) =>
        RateLimitPartition.GetFixedWindowLimiter(http.Connection.RemoteIpAddress?.ToString() ?? "unknown", _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = permits,
            Window = TimeSpan.FromSeconds(windowSeconds),
            QueueLimit = 0,
        });
}
