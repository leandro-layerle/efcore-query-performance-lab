namespace EfCore.QueryPerformanceLab.Dtos;

public sealed record ScenarioResultDto(
    string Scenario,
    string Purpose,
    string Recommendation,
    long ElapsedMilliseconds,
    int SqlCommandCount,
    string SqlEndpoint,
    IReadOnlyList<string> Notes,
    object? Result);