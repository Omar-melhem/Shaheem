namespace Shahm.Modules.Pricing.Domain;

/// <summary>
/// The full fixed delivery fee for one Merchant and one destination (D-A95): per Merchant and
/// area/subdivision, 500-fils steps, no distance pricing, no inheritance. Independent of coverage.
/// </summary>
public sealed class MerchantAreaPrice
{
    /// <summary>The Merchant this price belongs to.</summary>
    public Guid MerchantId { get; set; }
    /// <summary>The destination area or subdivision.</summary>
    public Guid AreaId { get; set; }
    /// <summary>Full delivery fee in fils: positive, a multiple of 500.</summary>
    public long DeliveryFeeFils { get; set; }
    /// <summary>False keeps the value but makes the destination unorderable.</summary>
    public bool IsActive { get; set; }
    /// <summary>Server time of the last change (UTC).</summary>
    public DateTimeOffset UpdatedAt { get; set; }
    /// <summary>The Admin who last set the price.</summary>
    public Guid UpdatedByUserId { get; set; }
}

/// <summary>A destination the Merchant currently covers (D-A95). The row's existence is the coverage.</summary>
public sealed class MerchantAreaCoverage
{
    /// <summary>The covering Merchant.</summary>
    public Guid MerchantId { get; set; }
    /// <summary>The covered destination.</summary>
    public Guid AreaId { get; set; }
    /// <summary>Server time the coverage was enabled (UTC).</summary>
    public DateTimeOffset EnabledAt { get; set; }
    /// <summary>The Admin who enabled the coverage.</summary>
    public Guid EnabledByUserId { get; set; }
}

/// <summary>The fee rule shared by validators and the schema.</summary>
public static class FeeRules
{
    /// <summary>0.500 JOD in fils.</summary>
    public const long StepFils = 500;

    /// <summary>Returns a field error code, or null when the fee is a positive multiple of 500 fils.</summary>
    public static string? Validate(long? fils) => fils switch
    {
        null => "delivery_fee_required",
        <= 0 => "delivery_fee_not_positive",
        _ when fils % StepFils != 0 => "delivery_fee_step",
        _ => null,
    };
}
