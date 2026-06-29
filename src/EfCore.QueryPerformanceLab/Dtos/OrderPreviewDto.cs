namespace EfCore.QueryPerformanceLab.Dtos;

public sealed record OrderPreviewDto(
    string OrderNumber,
    string CustomerName,
    int ItemsCount,
    int PaymentsCount,
    int ShipmentsCount,
    int AuditLogsCount,
    int EstimatedJoinedRowsWhenUsingMultipleCollectionIncludes);
