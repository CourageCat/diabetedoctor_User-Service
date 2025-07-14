using System.Text.Json.Serialization;
using UserService.Domain.Enums;

namespace UserService.Contract.DTOs;

public record CarePlanMeasurementItemDto(
    [property: JsonPropertyName("recordType")] RecordEnum RecordType,
    [property: JsonPropertyName("period")] HealthCarePlanPeriodEnum Period,
    [property: JsonPropertyName("subtype")] HealthCarePlanSubTypeEnum? Subtype,
    [property: JsonPropertyName("reason")] string Reason,
    DateTime? ScheduledAt = null,
    DateTime? MeasuredAt = null,
    bool? IsCompleted = false
);