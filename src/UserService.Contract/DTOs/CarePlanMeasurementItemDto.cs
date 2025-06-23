using System.Text.Json.Serialization;

namespace UserService.Contract.DTOs;

public record CarePlanMeasurementItemDto(
    [property: JsonPropertyName("recordType")] RecordEnum RecordType,
    [property: JsonPropertyName("period")] string Period,
    [property: JsonPropertyName("subtype")] string? Subtype,
    [property: JsonPropertyName("reason")] string Reason,
    DateTime? ScheduledAt = null,
    DateTime? MeasuredAt = null,
    bool? IsCompleted = false
);