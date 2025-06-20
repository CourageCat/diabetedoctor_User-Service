using System.Net.Http.Json;

namespace UserService.Application.UseCases.V1.Events;

public sealed class PatientChangedDomainEventHandler
    : IDomainEventHandler<Domain.Events.PatientProfileCreatedDomainEvent>
{
    private readonly IHttpClientFactory _httpClientFactory;

    public PatientChangedDomainEventHandler(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task Handle(PatientProfileCreatedDomainEvent @event, CancellationToken cancellationToken)
    {
        var patientProfile = @event.PatientProfile;
        var age = DateTime.Today.Year - patientProfile.DateOfBirth.Year;
        if (patientProfile.DateOfBirth.Date > DateTime.Today.AddYears(-age)) age--;

        var gender = patientProfile.Gender.ToEnum<GenderType, GenderEnum>().GetDescription();

        var height = patientProfile.HealthRecords.FirstOrDefault(r => r.RecordType == RecordType.Height)?.RecordValue as HeightValue;
        var weight = patientProfile.HealthRecords.FirstOrDefault(r => r.RecordType == RecordType.Weight)?.RecordValue as WeightValue;

        float bmi = 0;
        if (weight?.Value != null && height?.Value != null && height.Value > 0)
        {
            var h = height.Value / 100f;
            bmi = (float)(weight.Value / (h * h));
        }

        var diabetesType = patientProfile.DiabetesType.ToEnum<DiabetesType, DiabetesEnum>().GetDescription();
        var insulinSchedule = patientProfile.DiabetesCondition.InsulinFrequency
            .ToEnumNullable<InsulinInjectionFrequencyType, InsulinInjectionFrequencyEnum>()
            ?.GetDescription();

        var complications = new List<string>();
        if (patientProfile.DiabetesCondition.HasComplications == true)
        {
            var complicationsList = patientProfile.DiabetesCondition.Complications?
                .Select(c => c.ToEnum<ComplicationType, ComplicationEnum>().GetDescription())
                .ToList();

            if (complicationsList != null)
            {
                if (!string.IsNullOrWhiteSpace(patientProfile.DiabetesCondition.OtherComplicationDescription))
                    complicationsList.Add(patientProfile.DiabetesCondition.OtherComplicationDescription);

                complications = complicationsList;
            }
        }

        var pastDiseases = new List<string>();
        if (patientProfile.MedicalHistoryForDiabetes?.Any() == true)
        {
            pastDiseases = patientProfile.MedicalHistoryForDiabetes
                .Select(p => p.ToEnum<MedicalHistoryForDiabetesType, MedicalHistoryForDiabetesEnum>().GetDescription())
                .ToList();
        }

        var lifestyle = new List<string>();
        if (patientProfile.DiabetesCondition.ExerciseFrequency != null)
        {
            var exerciseDesc = patientProfile.DiabetesCondition.ExerciseFrequency
                .ToEnumNullable<ExerciseFrequencyType, ExerciseFrequencyEnum>()
                ?.GetDescription();
            if (!string.IsNullOrEmpty(exerciseDesc)) lifestyle.Add(exerciseDesc);
        }

        var treatmentMethods = new List<string>();
        var method = patientProfile.DiabetesCondition.Type2TreatmentMethod
            .ToEnumNullable<TreatmentMethodType, TreatmentMethodEnum>()
            ?.GetDescription();
        if (!string.IsNullOrEmpty(method)) treatmentMethods.Add(method);

        if (treatmentMethods.Count == 0)
            treatmentMethods = ["insulin", "ăn uống", "uống thuốc"]; // fallback

        var carePlanRequest = new CarePlanRequestDto(
            PatientId: patientProfile.Id.ToString(),
            Age: age,
            Gender: gender,
            Bmi: bmi,
            DiabetesType: diabetesType,
            InsulinSchedule: insulinSchedule,
            Complications: complications,
            PastDiseases: pastDiseases,
            Lifestyle: lifestyle,
            TreatmentMethods: treatmentMethods
        );

        var httpClient = _httpClientFactory.CreateClient("AiService");

        var response = await httpClient.PostAsJsonAsync(
            "create-careplan",
            carePlanRequest,
            cancellationToken
        );

        response.EnsureSuccessStatusCode();

        var carePlanResult = await response.Content.ReadAsStringAsync(cancellationToken);
        Console.WriteLine("Care plan AI response: " + carePlanResult);
    }
}
