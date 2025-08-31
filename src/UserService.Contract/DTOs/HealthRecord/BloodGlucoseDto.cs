namespace UserService.Contract.DTOs.HealthRecord;

public record BloodGlucoseDto
{
    public double Value  { get; init; }
    public TimeOnly Time { get; init; }
    public string Context { get; init; } = null!;
}