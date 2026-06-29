namespace EfCore.QueryPerformanceLab.Dtos;

public sealed record LabRunDto(
    string OrderNumber,
    DateTime ExecutedAtUtc,
    IReadOnlyList<ScenarioResultDto> Scenarios);
