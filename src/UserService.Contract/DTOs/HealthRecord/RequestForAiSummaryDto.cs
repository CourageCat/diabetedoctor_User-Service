namespace UserService.Contract.DTOs.HealthRecord;

public record RequestForAiSummaryDto
{
    public string? BloodPressure { get; init; } = string.Empty;
    public string Bmi { get; init; } = string.Empty;
    public string? BloodGlucoseList { get; init; }
}