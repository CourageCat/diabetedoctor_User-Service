namespace UserService.Domain.ValueObjects;

public class SingleValue : HealthRecordValue
{
    public decimal Value { get; private set; }
    public SingleValue(decimal value, string unit) : base(unit)
    {
        if (value < 0) throw new ArgumentException("Value must be non-negative");
        Value = value;
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}