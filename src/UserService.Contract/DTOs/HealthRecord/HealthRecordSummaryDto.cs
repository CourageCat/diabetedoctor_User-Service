namespace UserService.Contract.DTOs.HealthRecord;

public record HealthRecordSummaryDto
{
    public string BloodGlucoseLevel { get; init; } = null!;
    public string AiSummary { get; init; } = null!;
}