namespace UserService.Contract.Services.Patients.Responses;

public record PatientProfileResponse
{
    public string PhoneNumber { get; init; } = null!;
    public string Avatar { get; init; } = null!;
    public string FullName { get; init; } = null!;
    public DateTime DateOfBirth { get; init; }
    public string Gender { get; init; } = null!;
    public string DiabetesType { get; init; } = null!;
    public string DiagnosisInfo { get; init; } = null!;
    public string DiabetesCondition { get; init; } = null!;
    public IEnumerable<string> MedicalHistories { get; init; } = [];
}
