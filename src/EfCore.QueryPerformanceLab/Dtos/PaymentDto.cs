namespace EfCore.QueryPerformanceLab.Dtos;

public sealed record PaymentDto(
    string Provider,
    string ExternalReference,
    string Status,
    decimal Amount,
    DateTime CreatedAtUtc,
    DateTime? PaidAtUtc);
