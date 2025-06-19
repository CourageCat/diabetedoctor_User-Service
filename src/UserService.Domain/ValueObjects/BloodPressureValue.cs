using System.Text.Json.Serialization;

namespace UserService.Domain.ValueObjects;

/// <summary>
/// Giá trị huyết áp (blood pressure), gồm huyết áp tâm thu và tâm trương, đơn vị thường là mmHg.
/// </summary>
public sealed class BloodPressureValue : HealthRecordValue
{
    public string Type => "blood_pressure";
    public double Systolic { get; } // Huyết áp tâm thu
    public double Diastolic { get; } // Huyết áp tâm trương
    public string Unit { get; } // Đơn vị
    public string? Note { get; }

    [JsonConstructor]
    public BloodPressureValue(double systolic, double diastolic, string unit, string? note = null)
    {
        Systolic = systolic;
        Diastolic = diastolic;
        Unit = unit;
        Note = note;
    }

    public static BloodPressureValue Of(double systolic, double diastolic, string unit)
    {
        if (systolic <= 0 || diastolic <= 0)
            throw new ArgumentException("Chỉ số đường huyết không được âm.");

        if (string.IsNullOrWhiteSpace(unit))
            throw new ArgumentException("Đơn vị bắt buộc.");

        return new BloodPressureValue(systolic, diastolic, unit.Trim());
    }
    
    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Systolic;
        yield return Diastolic;
        yield return Unit;
    }
}
