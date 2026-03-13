namespace SchadLogistics.Domain.Entities;

public class Carrier
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public string ContactEmail { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    // Navigation properties
    public ICollection<Shipment> Shipments { get; set; } = new List<Shipment>();
}
