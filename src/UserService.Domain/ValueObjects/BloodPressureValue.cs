namespace UserService.Domain.ValueObjects;

/// <summary>
/// Giá trị huyết áp (blood pressure), gồm huyết áp tâm thu và tâm trương, đơn vị thường là mmHg.
/// </summary>
public sealed class BloodPressureValue : HealthRecordValue
{
    public int Systolic { get; } // Huyết áp tâm thu
    public int Diastolic { get; } // Huyết áp tâm trương
    public string Unit { get; } // Đơn vị
    
    private BloodPressureValue() { }

    private BloodPressureValue(int systolic, int diastolic, string unit)
    {
        Systolic = systolic;
        Diastolic = diastolic;
        Unit = unit;
    }

    public static BloodPressureValue Of(int systolic, int diastolic, string unit)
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
