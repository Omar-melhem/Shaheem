using NetTopologySuite.Geometries;

namespace Shahm.Modules.Accounts.Domain;

/// <summary>
/// An independent Merchant branch with exactly one sign-in account (D-A94: no parent or group).
/// <see cref="IsActive"/> is commercial activation and is separate from <c>auth.users.is_active</c>.
/// Credentials live only in <c>auth.users</c>.
/// </summary>
public sealed class Merchant
{
    /// <summary>Primary key of the Merchant branch (not the user id).</summary>
    public Guid Id { get; set; }
    /// <summary>The branch's single sign-in account in <c>auth.users</c>; unique.</summary>
    public Guid UserId { get; set; }
    /// <summary>Store name; not blank, at most 100 characters.</summary>
    public string StoreName { get; set; } = "";

    /// <summary>One of the seeded category codes. Null and legacy codes are preserved as stored.</summary>
    public string? CategoryCode { get; set; }

    /// <summary>Store phone: 10 Latin digits after normalization.</summary>
    public string StorePhoneNumber { get; set; } = "";
    /// <summary>Commercial activation, separate from the login's activity.</summary>
    public bool IsActive { get; set; }
    /// <summary>Server time of creation (UTC).</summary>
    public DateTimeOffset CreatedAt { get; set; }
    /// <summary>Server time of the last change (UTC).</summary>
    public DateTimeOffset UpdatedAt { get; set; }
    /// <summary>The Admin who created the branch.</summary>
    public Guid CreatedByUserId { get; set; }
}

/// <summary>
/// The Merchant's single current pickup point (D-A94): exact coordinates, never (0,0), with no
/// geofence or containment check. X is longitude and Y is latitude (SRID 4326).
/// </summary>
public sealed class MerchantPickupLocation
{
    /// <summary>Primary key of the pickup point.</summary>
    public Guid Id { get; set; }
    /// <summary>The owning Merchant; one pickup point per Merchant.</summary>
    public Guid MerchantId { get; set; }
    /// <summary>The area or subdivision chosen for the pickup; the governorate follows from it.</summary>
    public Guid AreaId { get; set; }
    /// <summary>Exact pickup coordinates as <c>geography(Point,4326)</c>; X = longitude, Y = latitude.</summary>
    public Point PickupPoint { get; set; } = null!;
    /// <summary>False blocks new orders from this pickup point.</summary>
    public bool IsActive { get; set; }
    /// <summary>Server time of creation (UTC).</summary>
    public DateTimeOffset CreatedAt { get; set; }
    /// <summary>Server time of the last coordinate or area change (UTC).</summary>
    public DateTimeOffset UpdatedAt { get; set; }
    /// <summary>The Admin who last set the pickup point.</summary>
    public Guid UpdatedByUserId { get; set; }
}

/// <summary>Merchant field limits and the coordinate rule shared by validators and the schema.</summary>
public static class MerchantRules
{
    /// <summary>Maximum store name length.</summary>
    public const int StoreNameMaxLength = 100;

    /// <summary>Returns a field error code, or null when the coordinates are valid and not (0,0).</summary>
    public static string? ValidateCoordinates(double? latitude, double? longitude)
    {
        if (latitude is null || longitude is null) return "coordinates_required";
        if (!double.IsFinite(latitude.Value) || !double.IsFinite(longitude.Value)) return "coordinates_invalid";
        if (latitude is < -90 or > 90 || longitude is < -180 or > 180) return "coordinates_out_of_range";
        if (latitude == 0 && longitude == 0) return "coordinates_null_island";
        return null;
    }

    /// <summary>Builds a WGS 84 point (X = longitude, Y = latitude).</summary>
    public static Point ToPoint(double latitude, double longitude) => new(longitude, latitude) { SRID = 4326 };
}
