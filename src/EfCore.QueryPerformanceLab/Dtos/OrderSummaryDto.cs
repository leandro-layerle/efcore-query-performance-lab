using EfCore.QueryPerformanceLab.Domain;

namespace EfCore.QueryPerformanceLab.Dtos;

public sealed record OrderSummaryDto(
    string OrderNumber,
    OrderStatus Status,
    decimal TotalAmount,
    string CustomerName,
    string CustomerEmail,
    bool CustomerIsVip,
    int ItemsCount,
    int PaymentsCount,
    int ShipmentsCount,
    int AuditLogsCount,
    PaymentStatus? LastPaymentStatus,
    ShipmentStatus? LastShipmentStatus);
