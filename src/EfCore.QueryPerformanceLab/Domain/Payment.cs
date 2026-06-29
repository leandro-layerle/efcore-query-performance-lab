namespace EfCore.QueryPerformanceLab.Domain;

public sealed class Payment
{
    public int Id { get; set; }
    public string Provider { get; set; } = string.Empty;
    public string ExternalReference { get; set; } = string.Empty;
    public PaymentStatus Status { get; set; }
    public decimal Amount { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? PaidAtUtc { get; set; }

    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;
}
