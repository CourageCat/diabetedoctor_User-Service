
namespace UserService.Domain.ValueObjects;

public class BloodPressureValue : HealthRecordValue
{
    public int Systolic { get; private set; } // Huyết áp tâm thu
    public int Diastolic { get; private set; } // Huyết áp tâm trương

    public BloodPressureValue(int systolic, int diastolic, string unit) : base(unit)
    {
        if (systolic <= 0 || diastolic <= 0)
            throw new ArgumentException("Blood pressure values must be positive");
        Systolic = systolic;
        Diastolic = diastolic;
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Systolic;
        yield return Diastolic;
    }
}
