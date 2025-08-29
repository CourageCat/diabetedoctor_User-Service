namespace UserService.Contract.DTOs;

public sealed record BmiValueDto(string Type, double Bmi, double WeightValue, double HeightValue, string bmiUnit, string WeightUnit, string HeightUnit, BmiLevelEnum Level)
    : HealthRecordValueDto(Type);
