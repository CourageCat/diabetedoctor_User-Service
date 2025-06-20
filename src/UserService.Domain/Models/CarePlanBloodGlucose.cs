namespace UserService.Domain.Models;

public sealed class CarePlanBloodGlucose : DomainEntity<Guid>
{
    public BloodGlucoseSchedule Schedule { get; private set; }
    public string Reason { get; private set; }
    public DateTime AiGeneratedAt { get; private set; }

    public Guid PatientProfileId { get; private set; }
    public PatientProfile PatientProfile { get; private set; }

    private CarePlanBloodGlucose() { } // for EF Core

    public CarePlanBloodGlucose(
        Guid id,
        Guid patientProfileId,
        BloodGlucoseSchedule schedule,
        string reason,
        DateTime aiGeneratedAt)
    {
        Id = id;
        PatientProfileId = patientProfileId;
        Schedule = schedule;
        Reason = reason;
        AiGeneratedAt = aiGeneratedAt;
    }

    public static CarePlanBloodGlucose Create(Guid patientProfileId, BloodGlucoseSchedule schedule, string reason, DateTime aiGeneratedAt, Guid? id = null)
    {
        var careplanBloodGlucose = new CarePlanBloodGlucose
        {
            Id = id ?? Guid.NewGuid(),
            PatientProfileId = patientProfileId,
            Schedule = schedule,
            Reason = reason,
            AiGeneratedAt = aiGeneratedAt
        };

        return careplanBloodGlucose;
    }
}
