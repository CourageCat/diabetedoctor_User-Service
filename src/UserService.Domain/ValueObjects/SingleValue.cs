using System.Text.Json.Serialization;

namespace UserService.Domain.ValueObjects;

/// <summary>
/// Giá trị sức khỏe đơn lẻ (single value), ví dụ như đường huyết, huyết áp tâm thu.
/// </summary>
public sealed class SingleValue : HealthRecordValue
{
    public string Type => "single";
    public double Value { get; } // Giá trị
    public string Unit { get; } // Đơn vị
    public string? Note { get; }

    [JsonConstructor]
    public SingleValue(double value, string unit, string? note = null)
    {
        Value = value;
        Unit = unit;
        Note = note;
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