using System.Text.Json.Serialization;

namespace UserService.Contract.DTOs;

public record CarePlanBloodGlucoseResponseDto(
    [property: JsonPropertyName("patientId")] string PatientId,
    [property: JsonPropertyName("glucoseSchedule")] BloodGlucoseScheduleDto GlucoseSchedule,
    [property: JsonPropertyName("reason")] string Reason,
    [property: JsonPropertyName("aiGeneratedAt")] DateTime AiGeneratedAt
);
