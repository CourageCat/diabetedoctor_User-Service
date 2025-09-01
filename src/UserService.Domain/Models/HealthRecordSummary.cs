using UserService.Contract.Enums;

namespace UserService.Domain.Models;

public sealed class HealthRecordSummary : DomainEntity<Guid>
{
    public Guid PatientProfileId { get; private set; }
    public BloodPressureLevelType BloodPressureLevel { get; private set; }
    public double? MeanBloodPressureValue { get; private set; }
    public BloodGlucoseLevelType BloodGlucoseLevel { get; private set; }
    public BmiLevelType BmiLevel { get; private set; }
    public double BmiValue { get; private set; }
    public string AssistantNote { get; private set; }
    public PatientProfile PatientProfile { get; private set; } = default!;

    private HealthRecordSummary()
    {
    }

    private HealthRecordSummary(Guid id, Guid patientId,
        BloodPressureLevelType bloodPressureLevel,
        double? meanBloodPressureValue,
        BloodGlucoseLevelType bloodGlucoseLevel,
        BmiLevelType bmiLevel,
        double bmiValue,
        string assistantNote)
    {
        Id = id;
        PatientProfileId = patientId;
        BloodPressureLevel = bloodPressureLevel;
        MeanBloodPressureValue = meanBloodPressureValue;
        BloodGlucoseLevel = bloodGlucoseLevel;
        BmiLevel = bmiLevel;
        BmiValue = bmiValue;
        AssistantNote = assistantNote.Trim();
        CreatedDate = DateTime.UtcNow;
        ModifiedDate = DateTime.UtcNow;
        IsDeleted = false;
    }

    public static HealthRecordSummary Create(Guid id, Guid patientId,
        BloodPressureLevelType bloodPressureLevel,
        double? meanBloodPressureValue,
        BloodGlucoseLevelType bloodGlucoseLevel,
        BmiLevelType bmiLevel,
        double bmiValue,
        string assistantNote)
        => new(id,  patientId, bloodPressureLevel, meanBloodPressureValue, bloodGlucoseLevel, bmiLevel, bmiValue, assistantNote);
}