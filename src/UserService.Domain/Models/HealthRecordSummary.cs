// using UserService.Contract.Enums;
//
// namespace UserService.Domain.Models;
//
// public sealed class HealthRecordSummary : DomainEntity<Guid>
// {
//     public Guid PatientProfileId { get; private set; }
//     public BloodPressureLevelEnum BloodPressureLevel { get; private set; }
//     public BloodGlucoseLevelEnum BloodGlucoseLevel { get; private set; }
//     public BmiLevelType BmiLevel { get; private set; }
//     public string AssistantNote { get; private set; }
//
//     private HealthRecordSummary() { }
//
//     private HealthRecordSummary(Guid patientId,
//         RecordType recordType,
//         HealthRecordValue recordValue,
//         DateTime measuredAt,
//         string? note = null,
//         string? assistantNote = null,
//         Guid? id = null)
//     {
//         Id = id ?? Guid.NewGuid();
//         PatientProfileId = patientId;
//         RecordType = recordType;
//         RecordValue = recordValue ?? throw new ArgumentNullException(nameof(recordValue));
//         MeasuredAt = measuredAt;
//         PersonNote = note?.Trim();
//         AssistantNote = assistantNote?.Trim();
//         CreatedDate = DateTime.UtcNow;
//         ModifiedDate = DateTime.UtcNow;
//         IsDeleted = false;
//     }
//
//     public static HealthRecord Create(Guid patientId, RecordType recordType, HealthRecordValue recordValue, DateTime measuredAt, string? personNote = null, string? assistantNote = null, Guid? id = null)
//         => new(patientId, recordType, recordValue, measuredAt, personNote, assistantNote, id);
//
//     public void UpdateRecord(HealthRecordValue newValue, DateTime measuredAt, string? note = null)
//     {
//         RecordValue = newValue ?? throw new ArgumentNullException(nameof(newValue));
//         MeasuredAt = measuredAt;
//         PersonNote = note?.Trim();
//     }
//
//     public void UpdateAiNote(string note)
//     {
//         AssistantNote = note?.Trim();
//     }
// }
