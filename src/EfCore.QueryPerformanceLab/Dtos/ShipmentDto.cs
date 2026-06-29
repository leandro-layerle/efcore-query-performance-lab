namespace EfCore.QueryPerformanceLab.Dtos;

public sealed record ShipmentDto(
    string Carrier,
    string TrackingNumber,
    string Status,
    DateTime CreatedAtUtc,
    DateTime? ShippedAtUtc,
    DateTime? DeliveredAtUtc);
