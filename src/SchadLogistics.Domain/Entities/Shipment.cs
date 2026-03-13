using SchadLogistics.Domain.Enums;

namespace SchadLogistics.Domain.Entities;

public class Shipment
{
    public int Id { get; set; }
    public string TrackingNumber { get; set; } = string.Empty;
    public string Origin { get; set; } = string.Empty;
    public string Destination { get; set; } = string.Empty;
    public ShipmentStatus Status { get; set; }
    public decimal Weight { get; set; }
    public int CarrierId { get; set; }
    public int ClientId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? EstimatedDelivery { get; set; }
    public DateTime? ActualDelivery { get; set; }

    // Navigation properties
    public Carrier? Carrier { get; set; }
    public Client? Client { get; set; }
}
