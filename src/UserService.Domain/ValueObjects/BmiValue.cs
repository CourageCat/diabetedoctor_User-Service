using System.Text.Json.Serialization;

namespace UserService.Domain.ValueObjects;

/// <summary>
/// Giá trị BMI (Body Mass Index) từ cân nặng và chiều cao
/// </summary>
public sealed class BmiValue : HealthRecordValue
{
    public string Type => "bmi";
    public double Weight { get; } // Cân nặng
    public double Height { get; } // Chiều cao
    public double Bmi { get; } // Chỉ số BMI tính toán
    public string WeightUnit { get; } // Đơn vị cân nặng
    public string HeightUnit { get; } // Đơn vị chiều cao
    public string BmiUnit { get; }
    public BmiLevelType Level { get; } // Phân loại BMI

    [JsonConstructor]
    public BmiValue(double weight, double height, double bmi, string weightUnit, string heightUnit, string bmiUnit, BmiLevelType level)
    {
        Weight = weight;
        Height = height;
        Bmi = bmi;
        WeightUnit = weightUnit;
        HeightUnit = heightUnit;
        BmiUnit = bmiUnit;
        Level = level;
    }

    private static BmiLevelType DetermineLevel(double bmi)
    {
        if (bmi < 18.5) return BmiLevelType.Underweight;
        if (bmi < 25) return BmiLevelType.Normal;
        if (bmi < 30) return BmiLevelType.Overweight;
        if (bmi < 35) return BmiLevelType.ObeseClass1;
        if (bmi < 40) return BmiLevelType.ObeseClass2;
        return BmiLevelType.ObeseClass3;
    }

    public static BmiValue Of(double weight, double height, string weightUnit = "kg", string heightUnit = "cm", string bmiUnit = "kg/m2")
    {
        if (weight <= 0)
            throw new ArgumentException("Chỉ số cân nặng phải lớn hơn 0.");

        if (height <= 0)
            throw new ArgumentException("Chỉ số chiều cao phải lớn hơn 0.");

        if (string.IsNullOrWhiteSpace(weightUnit))
            throw new ArgumentException("Đơn vị cân nặng bắt buộc.");

        if (string.IsNullOrWhiteSpace(heightUnit))
            throw new ArgumentException("Đơn vị chiều cao bắt buộc.");

        // Convert height to meters if given in cm
        double heightInMeters = heightUnit.ToLower() == "cm" ? height / 100.0 : height;

        double bmi = weight / (heightInMeters * heightInMeters);
        var level = DetermineLevel(bmi);

        return new BmiValue(weight, height, Math.Round(bmi, 2), weightUnit.Trim(), heightUnit.Trim(), bmiUnit.Trim(), level);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Weight;
        yield return Height;
        yield return Bmi;
        yield return WeightUnit;
        yield return HeightUnit;
        yield return BmiUnit;
    }
}
