namespace UserService.Contract.DTOs;

public record CarePlanRequestDto(
    string PatientId,
    int Age,
    string Gender,
    double Bmi,
    string DiabetesType,
    string InsulinSchedule,
    List<string> Complications,
    List<string> PastDiseases,
    List<string> Lifestyle,
    List<string> TreatmentMethods
);
