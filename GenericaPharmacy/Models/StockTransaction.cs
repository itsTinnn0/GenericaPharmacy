namespace GenericaPharmacy;

// One stock-in or stock-out of a medicine
public class StockTransaction
{
    public int TransactionId { get; set; }
    public string MedicineId { get; set; } = string.Empty;
    public string MedicineName { get; set; } = string.Empty;
    public DateTime? DateIn { get; set; }
    public int QuantityIn { get; set; }
    public DateTime? DateOut { get; set; }
    public int QuantityOut { get; set; }
    public int TotalQuantity { get; set; }
}