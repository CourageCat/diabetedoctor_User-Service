namespace UserService.Domain.ValueObjects;

/// <summary>
/// Giá trị sức khỏe đơn lẻ (single value), ví dụ như đường huyết, huyết áp tâm thu.
/// </summary>
public sealed class SingleValue : HealthRecordValue
{
    public double Value { get; } // Giá trị
    public string Unit { get; } // Đơn vị

    private SingleValue() { }

    private SingleValue(double value, string unit)
    {
        Value = value;
        Unit = unit;
    }

    public static SingleValue Of(double value, string unit)
    {
        if (value < 0)
            throw new ArgumentException("Giá trị không được âm.");

        if (string.IsNullOrWhiteSpace(unit))
            throw new ArgumentException("Đơn vị bắt buộc.");
        
        return new SingleValue(value, unit.Trim());
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
        yield return Unit;
    }
}