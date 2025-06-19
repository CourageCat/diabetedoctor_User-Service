using UserService.Contract.Commons.Constants;

namespace UserService.Application.Mapping;

public static class RecordTypeUnitMapping
{
    public static readonly Dictionary<RecordType, string> UnitMap = new()
    {
        { RecordType.Weight, MeasurementUnits.Weight.Unit },
        { RecordType.BloodPressure, MeasurementUnits.BloodPressure.Unit },
        { RecordType.BloodGlucose, MeasurementUnits.Glucose.Unit },
        { RecordType.HbA1c, MeasurementUnits.HbA1c.Unit }
    };
}