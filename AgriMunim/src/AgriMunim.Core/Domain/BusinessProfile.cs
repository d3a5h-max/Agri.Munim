namespace AgriMunim.Core.Domain;

/// <summary>
/// The single business record the shop sets up on first launch. One shop, one profile.
/// </summary>
public sealed class BusinessProfile
{
    public string ShopName { get; set; } = string.Empty;
    public string OwnerName { get; set; } = string.Empty;
    public string AddressLine1 { get; set; } = string.Empty;
    public string? AddressLine2 { get; set; }
    public string City { get; set; } = string.Empty;
    public int StateCode { get; set; } = 27;
    public string PinCode { get; set; } = string.Empty;
    public string MobileNumber { get; set; } = string.Empty;
    public string? AlternateMobileNumber { get; set; }
    public string? Email { get; set; }
    public string? Gstin { get; set; }
    public GstRegistrationType GstRegistrationType { get; set; } = GstRegistrationType.Unregistered;
    public BusinessType BusinessType { get; set; } = BusinessType.Retailer;
    public AppLanguage Language { get; set; } = AppLanguage.English;
    public AppLanguage InvoiceLanguage { get; set; } = AppLanguage.English;
    public string InvoicePrefix { get; set; } = "INV";
    public string PaperSize { get; set; } = "A4";
    public string FinancialYear { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    public bool IsComplete => !string.IsNullOrWhiteSpace(ShopName)
                              && !string.IsNullOrWhiteSpace(OwnerName)
                              && !string.IsNullOrWhiteSpace(MobileNumber);
}
