namespace GenericaPharmacy;

public class Supplier
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string ContactPerson { get; set; } = string.Empty;
    public string MobileNumber { get; set; } = string.Empty;
    public string LandlineNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Street { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string ZipCode { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public string FullAddress =>
        string.Join(", ", new[] { Street, City, ZipCode }.Where(part => !string.IsNullOrWhiteSpace(part)));

    public Supplier Clone() => (Supplier)MemberwiseClone();
}