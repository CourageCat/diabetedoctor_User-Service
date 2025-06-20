using System.Text;
using System.Text.Json;

namespace UserService.Application.UseCases.V1.Events;

public sealed class PatientChangedDomainEventHandler
    : IDomainEventHandler<Domain.Events.PatientProfileCreatedDomainEvent>
{
    private readonly IHttpClientFactory _httpClientFactory;

    private readonly IUnitOfWork _unitOfWork;
    private readonly IRepositoryBase<PatientProfile, Guid> _patientProfileRepository;
    private readonly IRepositoryBase<CarePlanBloodGlucose, Guid> _bloodGlucoseScheduleRepository;

    public PatientChangedDomainEventHandler(
        IHttpClientFactory httpClientFactory,
        IUnitOfWork unitOfWork,
        IRepositoryBase<PatientProfile, Guid> patientProfileRepository,
        IRepositoryBase<CarePlanBloodGlucose, Guid> bloodGlucoseScheduleRepository)
    {
        _httpClientFactory = httpClientFactory;
        _unitOfWork = unitOfWork;
        _patientProfileRepository = patientProfileRepository;
        _bloodGlucoseScheduleRepository = bloodGlucoseScheduleRepository;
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

        var lifestyle = patientProfile.DiabetesCondition.ExerciseFrequency
                .ToEnumNullable<ExerciseFrequencyType, ExerciseFrequencyEnum>()
                ?.GetDescription();

        var treatmentMethod = "Không có phương pháp điều trị";
        if (patientProfile.DiabetesType == DiabetesType.Type1)
        {
            treatmentMethod = TreatmentMethodEnum.InsulinInjection.GetDescription();
        }
        else
        {
            treatmentMethod = patientProfile.DiabetesCondition.Type2TreatmentMethod
                .ToEnumNullable<TreatmentMethodType, TreatmentMethodEnum>()
                ?.GetDescription();
        }

        var carePlanRequest = new CarePlanRequestDto(
            PatientId: patientProfile.Id.ToString(),
            Age: age,
            Gender: gender,
            Bmi: bmi,
            DiabetesType: diabetesType,
            InsulinSchedule: insulinSchedule ?? "Không có tần suất tiêm Insulin",
            Complications: complications,
            TreatmentMethod: treatmentMethod ?? "Không có phương pháp điều trị",
            PastDiseases: pastDiseases,
            Lifestyle: lifestyle ?? "Không có tập thể dục"
        );

        var json = JsonSerializer.Serialize(carePlanRequest, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var httpClient = _httpClientFactory.CreateClient("AiService");

        var response = await httpClient.PostAsync("create-careplan", content, cancellationToken);

        response.EnsureSuccessStatusCode();

        var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);

        var carePlanResponse = JsonSerializer.Deserialize<CarePlanBloodGlucoseResponseDto>(responseContent, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true
        });

        var bloodGlucoseSchedule = BloodGlucoseSchedule.Of
            (carePlanResponse.GlucoseSchedule.MorningBefore,
            carePlanResponse.GlucoseSchedule.MorningAfter,
            carePlanResponse.GlucoseSchedule.NoonBefore,
            carePlanResponse.GlucoseSchedule.NoonAfter,
            carePlanResponse.GlucoseSchedule.AfternoonBefore,
            carePlanResponse.GlucoseSchedule.AfternoonAfter,
            carePlanResponse.GlucoseSchedule.BeforeSleep);

        var aiGeneratedAt = DateTime.SpecifyKind(carePlanResponse.AiGeneratedAt, DateTimeKind.Utc);

        var carePlanBloodGlucose = CarePlanBloodGlucose.Create
            (patientProfile.Id, bloodGlucoseSchedule, carePlanResponse.Reason, aiGeneratedAt);

        _bloodGlucoseScheduleRepository.Add(carePlanBloodGlucose);
        patientProfile.AddBloodGlucoseSchedulePlan(carePlanBloodGlucose);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
