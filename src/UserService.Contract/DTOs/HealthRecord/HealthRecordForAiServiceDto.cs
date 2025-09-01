namespace UserService.Contract.DTOs.HealthRecord;

public record HealthRecordForAiServiceDto
{
    public string UserId  { get; init; } = null!;
    public string PatientId { get; init; } = null!;
    public string Type { get; init; } = null!;
    public string Unit { get; init; } = null!;
    public double Value { get; init; }
    public string? Subtype { get; init; }
    public DateTime Timestamp { get; init; }
}