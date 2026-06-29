using EfCore.QueryPerformanceLab.Domain;

namespace EfCore.QueryPerformanceLab.Dtos;

public sealed record OrderGraphDto(
    string OrderNumber,
    string Status,
    decimal TotalAmount,
    string CustomerName,
    string CustomerEmail,
    int ItemsCount,
    int PaymentsCount,
    int ShipmentsCount,
    int AuditLogsCount,
    int EstimatedJoinedRowsWhenUsingMultipleCollectionIncludes,
    IReadOnlyList<OrderItemDto> ItemsSample,
    IReadOnlyList<PaymentDto> PaymentsSample,
    IReadOnlyList<ShipmentDto> ShipmentsSample,
    IReadOnlyList<AuditLogDto> AuditLogsSample)
{
    public static OrderGraphDto From(Order order)
    {
        var itemsCount = order.Items.Count;
        var paymentsCount = order.Payments.Count;
        var shipmentsCount = order.Shipments.Count;
        var auditLogsCount = order.AuditLogs.Count;

        return new OrderGraphDto(
            order.OrderNumber,
            order.Status.ToString(),
            order.TotalAmount,
            order.Customer.FullName,
            order.Customer.Email,
            itemsCount,
            paymentsCount,
            shipmentsCount,
            auditLogsCount,
            EstimateJoinedRows(itemsCount, paymentsCount, shipmentsCount, auditLogsCount),
            order.Items
                .OrderBy(x => x.Id)
                .Take(5)
                .Select(x => new OrderItemDto(x.ProductName, x.Quantity, x.UnitPrice, x.Quantity * x.UnitPrice))
                .ToList(),
            order.Payments
                .OrderBy(x => x.Id)
                .Take(5)
                .Select(x => new PaymentDto(x.Provider, x.ExternalReference, x.Status.ToString(), x.Amount, x.CreatedAtUtc, x.PaidAtUtc))
                .ToList(),
            order.Shipments
                .OrderBy(x => x.Id)
                .Take(5)
                .Select(x => new ShipmentDto(x.Carrier, x.TrackingNumber, x.Status.ToString(), x.CreatedAtUtc, x.ShippedAtUtc, x.DeliveredAtUtc))
                .ToList(),
            order.AuditLogs
                .OrderByDescending(x => x.CreatedAtUtc)
                .Take(5)
                .Select(x => new AuditLogDto(x.EventType, x.Message, x.CreatedAtUtc))
                .ToList());
    }

    private static int EstimateJoinedRows(params int[] collectionCounts)
    {
        var result = 1;

        foreach (var count in collectionCounts)
        {
            result *= Math.Max(1, count);
        }

        return result;
    }
}
