namespace EfCore.QueryPerformanceLab.Domain;

public sealed class OrderAuditLog
{
    public int Id { get; set; }
    public string EventType { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }

    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;
}
