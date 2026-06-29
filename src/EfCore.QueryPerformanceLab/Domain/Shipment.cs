namespace EfCore.QueryPerformanceLab.Domain;

public sealed class Shipment
{
    public int Id { get; set; }
    public string Carrier { get; set; } = string.Empty;
    public string TrackingNumber { get; set; } = string.Empty;
    public ShipmentStatus Status { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? ShippedAtUtc { get; set; }
    public DateTime? DeliveredAtUtc { get; set; }

    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;
}
