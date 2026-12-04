using System.Text.Json.Serialization;

namespace GenericaPharmacy;

public class Medicine
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Dosage { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string SupplierId { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public int ReorderLevel { get; set; } = 20;
    public DateTime? ExpiryDate { get; set; }

    [JsonIgnore]
    public string DisplayName => string.IsNullOrWhiteSpace(Dosage) ? Name : $"{Name} {Dosage}";

    [JsonIgnore]
    public string StockStatus =>
        Quantity <= 0 ? StockStatuses.OutOfStock :
        Quantity <= ReorderLevel ? StockStatuses.LowStock :
        StockStatuses.InStock;

    [JsonIgnore]
    public int? DaysToExpiry => ExpiryDate.HasValue ? (int)(ExpiryDate.Value.Date - DateTime.Today).TotalDays : null;

    // Approaching expiration = expires within the next 5 months
    [JsonIgnore]
    public string ExpiryStatus
    {
        get
        {
            if (!ExpiryDate.HasValue) return ExpiryStatuses.NoDate;

            DateTime date = ExpiryDate.Value.Date;
            if (date < DateTime.Today) return ExpiryStatuses.Expired;
            if (date <= DateTime.Today.AddMonths(5)) return ExpiryStatuses.Approaching;
            return ExpiryStatuses.Valid;
        }
    }

    public Medicine Clone() => (Medicine)MemberwiseClone();
}

public static class StockStatuses
{
    public const string InStock = "In stock";
    public const string LowStock = "Low stock";
    public const string OutOfStock = "Out of stock";
}

public static class ExpiryStatuses
{
    public const string Expired = "Expired";
    public const string Approaching = "Approaching expiration";
    public const string Valid = "Valid";
    public const string NoDate = "No date";
}