namespace EfCore.QueryPerformanceLab.Dtos;

public sealed record AuditLogDto(
    string EventType,
    string Message,
    DateTime CreatedAtUtc);
