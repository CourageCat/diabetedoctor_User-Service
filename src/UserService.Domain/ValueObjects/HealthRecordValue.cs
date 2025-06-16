namespace UserService.Domain.ValueObjects;

public abstract class HealthRecordValue : ValueObject
{
    public string Unit { get; protected set; } = default!;
    protected HealthRecordValue(string unit)
    {
        if (string.IsNullOrWhiteSpace(unit))
            throw new ArgumentException("Unit must be provided", nameof(unit));
        Unit = unit;
    }
}
