using UserService.Contract.DTOs.Doctor;

namespace UserService.Contract.Services.Patients.Responses;

public record HealthRecordSummaryResponse
{
    public string Id { get; init; } = null!;
    public BloodPressureLevelEnum BloodPressureLevel { get; init; }
    public double? MeanBloodPressureValue { get; init; }
    public BloodGlucoseLevelEnum BloodGlucoseLevel { get; init; }
    public BmiLevelEnum BmiLevel { get; init; }
    public double BmiValue { get; init; }
    public List<string> AssistantNote { get; init; } = null!;
    public DateTime CreatedDate { get; init; }
}