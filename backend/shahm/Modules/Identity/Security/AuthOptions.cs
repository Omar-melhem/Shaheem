using Microsoft.Extensions.Options;

namespace Shahm.Modules.Identity.Security;

/// <summary>
/// Authentication configuration (section <c>Auth</c>). Session, password and username-reservation
/// values are POLICY: the <c>local-test</c> profile carries technical proposals (D-P44, D-P53,
/// D-P45) and is refused outside Development/Testing. Any other profile must name the owner
/// decisions that approved its values, or the application does not start.
/// </summary>
public sealed class AuthOptions
{
    public const string Section = "Auth";
    public const string LocalTestProfile = "local-test";

    /// <summary><c>local-test</c>, or a name for an owner-approved policy set.</summary>
    public string PolicyProfile { get; set; } = "";

    public JwtOptions Jwt { get; set; } = new();
    public SessionPolicyOptions Session { get; set; } = new();
    public PasswordPolicyOptions Password { get; set; } = new();
    public LockoutPolicyOptions Lockout { get; set; } = new();
    public AuthRateLimitOptions RateLimits { get; set; } = new();
    public BrowserOptions Browser { get; set; } = new();
    public PolicyApprovals Approvals { get; set; } = new();

    /// <summary>
    /// Base64 key (≥ 32 bytes) for HMAC fingerprints of secret-bearing Admin commands. Must differ
    /// from the JWT signing key and never be persisted in the database.
    /// </summary>
    public string IdempotencyFingerprintKey { get; set; } = "";

    public bool IsLocalTestProfile => string.Equals(PolicyProfile, LocalTestProfile, StringComparison.Ordinal);

    /// <summary>Admin account creation needs a username reservation design (D-P45).</summary>
    public bool AccountProvisioningEnabled =>
        IsLocalTestProfile || !string.IsNullOrWhiteSpace(Approvals.UsernameReservationDecision);
}

public sealed class JwtOptions
{
    public string Issuer { get; set; } = "";
    public string Audience { get; set; } = "";

    /// <summary>Base64 HMAC-SHA256 key, at least 32 bytes. Supplied by user secrets or the deployment secret store.</summary>
    public string SigningKey { get; set; } = "";

    /// <summary>Approved access-token lifetime is 15 minutes (D-A53/D-A97).</summary>
    public int AccessTokenMinutes { get; set; } = 15;

    public int ClockSkewSeconds { get; set; } = 30;
}

public sealed class SessionPolicyOptions
{
    /// <summary>Only <c>fixed</c> is implemented: the session ends at login + lifetime (D-P44 proposal).</summary>
    public string Mode { get; set; } = "fixed";

    public int LifetimeDays { get; set; } = 30;
}

public sealed class PasswordPolicyOptions
{
    /// <summary>Minimum Unicode code points for Admin-set passwords (local proposal: 15).</summary>
    public int MinCodePoints { get; set; } = 15;

    /// <summary>Maximum Unicode code points (128).</summary>
    public int MaxCodePoints { get; set; } = 128;
}

public sealed class LockoutPolicyOptions
{
    public int MaxFailedAttempts { get; set; } = 10;
    public int LockoutMinutes { get; set; } = 15;
}

public sealed class AuthRateLimitOptions
{
    /// <summary>Login attempts per client network address per window.</summary>
    public int LoginPerIpPermits { get; set; } = 30;

    /// <summary>Login attempts per normalized username per window, whether or not the account exists.</summary>
    public int LoginPerUsernamePermits { get; set; } = 10;

    public int RefreshPerIpPermits { get; set; } = 60;
    public int WindowSeconds { get; set; } = 60;
}

public sealed class BrowserOptions
{
    /// <summary>Exact origins of the Admin and Merchant portals (CORS and Origin checks).</summary>
    public string[] AllowedOrigins { get; set; } = [];

    /// <summary>Host-only cookie; the <c>__Host-</c> prefix forces Secure, Path=/ and no Domain.</summary>
    public string RefreshCookieName { get; set; } = "__Host-shahm_refresh";

    /// <summary><c>Strict</c> (default) or <c>Lax</c>, chosen for the approved deployment topology.</summary>
    public string SameSite { get; set; } = "Strict";

    /// <summary>Header browsers must send with cookie-backed calls (forces a CORS preflight).</summary>
    public string CsrfHeaderName { get; set; } = "X-Shahm-Csrf";
}

/// <summary>Owner decision references that make a non-local policy set legitimate.</summary>
public sealed class PolicyApprovals
{
    public string SessionPolicyDecision { get; set; } = "";
    public string PasswordPolicyDecision { get; set; } = "";
    public string UsernameReservationDecision { get; set; } = "";
}

/// <summary>Fails startup when the authentication configuration is unsafe or unapproved.</summary>
public sealed class AuthOptionsValidator(IHostEnvironment environment) : IValidateOptions<AuthOptions>
{
    public ValidateOptionsResult Validate(string? name, AuthOptions o)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(o.PolicyProfile))
            errors.Add("Auth:PolicyProfile is required.");
        else if (o.IsLocalTestProfile && !(environment.IsDevelopment() || environment.IsEnvironment("Testing")))
            errors.Add("The local-test auth policy profile is allowed only in Development or Testing.");
        else if (!o.IsLocalTestProfile &&
                 (string.IsNullOrWhiteSpace(o.Approvals.SessionPolicyDecision) ||
                  string.IsNullOrWhiteSpace(o.Approvals.PasswordPolicyDecision)))
            errors.Add("A non-local auth profile must reference the owner-approved session (D-P44) and password (D-P53) decisions.");

        if (string.IsNullOrWhiteSpace(o.Jwt.Issuer)) errors.Add("Auth:Jwt:Issuer is required.");
        if (string.IsNullOrWhiteSpace(o.Jwt.Audience)) errors.Add("Auth:Jwt:Audience is required.");
        var signingKey = DecodeKey(o.Jwt.SigningKey);
        if (signingKey is null || signingKey.Length < 32)
            errors.Add("Auth:Jwt:SigningKey must be a base64 value of at least 32 bytes (use user secrets or the deployment secret store).");
        if (o.Jwt.AccessTokenMinutes is < 1 or > 15) errors.Add("Auth:Jwt:AccessTokenMinutes must be 1–15 (approved: 15).");
        if (o.Jwt.ClockSkewSeconds is < 0 or > 120) errors.Add("Auth:Jwt:ClockSkewSeconds must be 0–120.");

        var fingerprintKey = DecodeKey(o.IdempotencyFingerprintKey);
        if (fingerprintKey is null || fingerprintKey.Length < 32)
            errors.Add("Auth:IdempotencyFingerprintKey must be a base64 value of at least 32 bytes.");
        else if (signingKey is not null && fingerprintKey.AsSpan().SequenceEqual(signingKey))
            errors.Add("Auth:IdempotencyFingerprintKey must differ from the JWT signing key.");

        if (!string.Equals(o.Session.Mode, "fixed", StringComparison.Ordinal))
            errors.Add("Auth:Session:Mode supports only 'fixed' (sliding sessions are not implemented; D-P44 open).");
        if (o.Session.LifetimeDays is < 1 or > 90) errors.Add("Auth:Session:LifetimeDays must be 1–90.");

        if (o.Password.MinCodePoints < 8) errors.Add("Auth:Password:MinCodePoints must be at least 8 (D-A65 floor).");
        if (o.Password.MaxCodePoints is < 64 or > 128) errors.Add("Auth:Password:MaxCodePoints must be 64–128.");
        if (o.Password.MinCodePoints > o.Password.MaxCodePoints) errors.Add("Auth:Password:MinCodePoints exceeds MaxCodePoints.");

        if (o.Lockout.MaxFailedAttempts < 1) errors.Add("Auth:Lockout:MaxFailedAttempts must be positive.");
        if (o.Lockout.LockoutMinutes < 1) errors.Add("Auth:Lockout:LockoutMinutes must be positive.");

        if (o.RateLimits.LoginPerIpPermits < 1 || o.RateLimits.LoginPerUsernamePermits < 1 ||
            o.RateLimits.RefreshPerIpPermits < 1 || o.RateLimits.WindowSeconds < 1)
            errors.Add("Auth:RateLimits values must be positive.");

        foreach (var origin in o.Browser.AllowedOrigins)
            if (!Uri.TryCreate(origin, UriKind.Absolute, out var uri) || uri.PathAndQuery != "/" || origin.EndsWith('/'))
                errors.Add($"Auth:Browser:AllowedOrigins entry '{origin}' must be an exact origin such as https://admin.example.");
        if (!o.Browser.RefreshCookieName.StartsWith("__Host-", StringComparison.Ordinal))
            errors.Add("Auth:Browser:RefreshCookieName must use the __Host- prefix.");
        if (o.Browser.SameSite is not ("Strict" or "Lax"))
            errors.Add("Auth:Browser:SameSite must be Strict or Lax.");
        if (string.IsNullOrWhiteSpace(o.Browser.CsrfHeaderName)) errors.Add("Auth:Browser:CsrfHeaderName is required.");

        return errors.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(errors);
    }

    internal static byte[]? DecodeKey(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        try { return Convert.FromBase64String(value); }
        catch (FormatException) { return null; }
    }
}
