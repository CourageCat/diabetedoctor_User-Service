using System.Text.Json.Serialization;

namespace UserService.Contract.DTOs;

public record BloodGlucoseScheduleDto(
    [property: JsonPropertyName("morningBefore")] bool MorningBefore,
    [property: JsonPropertyName("morningAfter")] bool MorningAfter,
    [property: JsonPropertyName("noonBefore")] bool NoonBefore,
    [property: JsonPropertyName("noonAfter")] bool NoonAfter,
    [property: JsonPropertyName("afternoonBefore")] bool AfternoonBefore,
    [property: JsonPropertyName("afternoonAfter")] bool AfternoonAfter,
    [property: JsonPropertyName("beforeSleep")] bool BeforeSleep
);
