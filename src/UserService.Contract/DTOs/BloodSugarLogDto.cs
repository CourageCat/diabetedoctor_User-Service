namespace UserService.Contract.DTOs;

public record BloodSugarLogDto(
    Guid? Id=null,
    DateTime? Timestamp=null,
    double? BloodSugarLevel=null,
    string? MeasurementType=null,
    string? Notes=null,
    string? MealInfo=null
);
