// using Microsoft.Extensions.Logging;
// using Microsoft.IdentityModel.Tokens;
// using System.Data;
// using System.Text;
// using System.Text.Json;
// using System.Text.Json.Serialization;
// using Microsoft.Extensions.Options;
// using UserService.Application.Helper;
// using UserService.Contract.Common.Constants;
// using UserService.Contract.EventBus.Abstractions;
// using UserService.Contract.EventBus.IntegrationEvents;
// using UserService.Contract.Infrastructure;
// using UserService.Contract.Settings;
//
// namespace UserService.Application.UseCases.V1.Events;
//
// public sealed class PatientChangedDomainEventHandler
//     : IDomainEventHandler<PatientProfileCreatedDomainEvent>
// {
//     private readonly IBackgroundTaskQueue _taskQueue;
//     private readonly IServiceScopeFactory _scopeFactory;
//     private readonly ILogger<PatientChangedDomainEventHandler> _logger;
//     private readonly IOutboxEventRepository _outboxEventRepository;
//     private readonly IUnitOfWork _unitOfWork;
//     private readonly KafkaSettings _kafkaSettings;
//
//     public PatientChangedDomainEventHandler(
//         IBackgroundTaskQueue taskQueue,
//         IServiceScopeFactory scopeFactory,
//         ILogger<PatientChangedDomainEventHandler> logger, IOutboxEventRepository outboxEventRepository, IUnitOfWork unitOfWork, IOptions<KafkaSettings> kafkaConfig)
//     {
//         _taskQueue = taskQueue;
//         _scopeFactory = scopeFactory;
//         _logger = logger;
//         _outboxEventRepository = outboxEventRepository;
//         _unitOfWork = unitOfWork;
//         _kafkaSettings = kafkaConfig.Value;
//     }
//
//     public Task Handle(PatientProfileCreatedDomainEvent @event, CancellationToken cancellationToken)
//     {
//         var patient = @event.PatientProfile;
//
//         _taskQueue.QueueBackgroundWorkItem(async token =>
//         {
//             using var scope = _scopeFactory.CreateScope();
//
//             try
//             {
//                 var httpClientFactory = scope.ServiceProvider.GetRequiredService<IHttpClientFactory>();
//                 var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
//                 var carePlantemplateRepo = scope.ServiceProvider.GetRequiredService<IRepositoryBase<CarePlanMeasurementTemplate, Guid>>();
//                 var carePlanInstanceRepo = scope.ServiceProvider.GetRequiredService<IRepositoryBase<CarePlanMeasurementInstance, Guid>>();
//
//                 var patientRepo = scope.ServiceProvider.GetRequiredService<IRepositoryBase<PatientProfile, Guid>>();
//
//                 var height = patient.HealthRecords.FirstOrDefault(h => h.RecordType == RecordType.Height)!.RecordValue as HeightValue;
//                 var weight = patient.HealthRecords.FirstOrDefault(h => h.RecordType == RecordType.Weight)!.RecordValue as WeightValue;
//
//                 //await GenerateCarePlanAsync(patient.Id, height.Value, weight.Value, httpClientFactory, unitOfWork, carePlantemplateRepo, carePlanInstanceRepo, patientRepo, token);
//
//                 //Publish Event
//                 var integrationEvent =
//                     OutboxEventExtension.ToOutboxEvent(_kafkaSettings.PatientTopic,
//                         MapToPatientCreatedProfileIntegrationEvent(patient));
//                 
//                 _outboxEventRepository.Add(integrationEvent); 
//                 await _unitOfWork.SaveChangesAsync(token);
//             }
//             catch (Exception ex)
//             {
//                 _logger.LogError(ex, "Failed to generate care plan in background for PatientProfileId: {PatientProfileId}", patient.Id);
//             }
//         });
//
//         return Task.CompletedTask;
//     }
//
//     private async Task GenerateCarePlanAsync(
//         Guid patientId,
//         double height,
//         double weight,
//         IHttpClientFactory httpClientFactory,
//         IUnitOfWork unitOfWork,
//         IRepositoryBase<CarePlanMeasurementTemplate, Guid> carePlanRepo,
//         IRepositoryBase<CarePlanMeasurementInstance, Guid> carePlanInstanceRepo,
//         IRepositoryBase<PatientProfile, Guid> patientRepo,
//         CancellationToken cancellationToken)
//     {
//         var patientProfile = await patientRepo.FindSingleAsync(x => x.Id == patientId, cancellationToken);
//         if (patientProfile == null) return;
//
//         var age = DateTime.Today.Year - patientProfile.DateOfBirth.Year;
//         if (patientProfile.DateOfBirth.Date > DateTime.Today.AddYears(-age)) age--;
//
//         var gender = patientProfile.Gender.ToEnum<GenderType, GenderEnum>().GetDescription();
//
//         var h = height / 100f;
//         float bmi = (float)(weight / (h * h));
//
//         var diabetesType = patientProfile.DiabetesType.ToEnum<DiabetesType, DiabetesEnum>().GetDescription();
//         var insulinSchedule = patientProfile.DiabetesCondition.InsulinFrequency
//             .ToEnumNullable<InsulinInjectionFrequencyType, InsulinInjectionFrequencyEnum>()
//             ?.GetDescription();
//
//         var complications = patientProfile.DiabetesCondition.HasComplications == true
//             ? (patientProfile.DiabetesCondition.Complications?
//                     .Select(c => c.ToEnum<ComplicationType, ComplicationEnum>().GetDescription())
//                     .ToList() ?? new List<string>())
//             : new List<string>();
//
//         if (!string.IsNullOrWhiteSpace(patientProfile.DiabetesCondition.OtherComplicationDescription))
//         {
//             complications.Add(patientProfile.DiabetesCondition.OtherComplicationDescription);
//         }
//
//         var pastDiseases = patientProfile.MedicalHistories?
//             .Select(p => p.ToEnum<MedicalHistoryForDiabetesType, MedicalHistoryForDiabetesEnum>().GetDescription())
//             .ToList() ?? new List<string>();
//
//         var lifestyle = patientProfile.DiabetesCondition.ExerciseFrequency
//             .ToEnumNullable<ExerciseFrequencyType, ExerciseFrequencyEnum>()
//             ?.GetDescription();
//
//         var treatmentMethod = patientProfile.DiabetesType == DiabetesType.Type1
//             ? TreatmentMethodEnum.InsulinInjection.GetDescription()
//             : patientProfile.DiabetesCondition.Type2TreatmentMethod
//                 .ToEnumNullable<TreatmentMethodType, TreatmentMethodEnum>()
//                 ?.GetDescription();
//
//         var request = new CarePlanRequestDto(
//             PatientId: patientProfile.Id.ToString(),
//             Age: age,
//             Gender: gender,
//             Bmi: bmi,
//             DiabetesType: diabetesType,
//             InsulinSchedule: insulinSchedule ?? "Không có tần suất tiêm Insulin",
//             Complications: complications,
//             TreatmentMethod: treatmentMethod ?? "Không có phương pháp điều trị",
//             PastDiseases: pastDiseases,
//             Lifestyle: lifestyle ?? "Không có tập thể dục"
//         );
//
//         var json = JsonSerializer.Serialize(request, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
//         var content = new StringContent(json, Encoding.UTF8, "application/json");
//
//         var httpClient = httpClientFactory.CreateClient("AiService");
//         var response = await httpClient.PostAsync("careplan/generate", content, cancellationToken);
//         response.EnsureSuccessStatusCode();
//
//         var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);
//
//         var carePlanDtos = JsonSerializer.Deserialize<List<CarePlanMeasurementItemDto>>(responseContent, new JsonSerializerOptions
//         {
//             PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
//             PropertyNameCaseInsensitive = true,
//             Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }
//         });
//
//         var carePlans = carePlanDtos.Select(x =>
//         {
//             return CarePlanMeasurementTemplate.Create(
//                 patientProfileId: patientId,
//                 recordType: x.RecordType.ToEnum<RecordEnum, RecordType>(),
//                 period: x.Period,
//                 subtype: x.Subtype.IsNullOrEmpty() == false ? x.Subtype == "null" ? null : x.Subtype : null,
//                 reason: x.Reason.IsNullOrEmpty() == false ? x.Reason : null);
//         }).ToList();
//
//         var carePlanInstances = GenerateMeasurementInstancesForPatient(carePlans);
//
//         carePlanInstanceRepo.AddRange(carePlanInstances);
//         carePlanRepo.AddRange(carePlans);
//         await unitOfWork.SaveChangesAsync(cancellationToken);
//     }
//
//     private static List<CarePlanMeasurementInstance> GenerateMeasurementInstancesForPatient(List<CarePlanMeasurementTemplate> templates)
//     {
//         var today = DateTime.UtcNow.Date;
//
//         var instances = new List<CarePlanMeasurementInstance>();
//
//         foreach (var measurement in templates)
//         {
//             for (int i = 0; i < 7; i++)
//             {
//                 var scheduledDate = today.AddDays(i); // lấy phần ngày, giờ = 0
//                 var time = MapPeriodToTime(measurement.Period); // TimeOnly
//
//                 var scheduledDateTime = DateTime.SpecifyKind(
//                     scheduledDate.Add(time.ToTimeSpan()), // cộng giờ vào ngày
//                     DateTimeKind.Utc
//                 );
//                 instances.Add(CarePlanMeasurementInstance.Create(
//                     template: measurement,
//                     patientProfileId: measurement.PatientProfileId,
//                     scheduledAt: scheduledDateTime
//                 ));
//             }
//         }
//
//         return instances;
//     }
//
//     private static TimeOnly MapPeriodToTime(string period)
//     {
//         return period switch
//         {
//             "morning" => new TimeOnly(6, 30),
//             "noon" => new TimeOnly(11, 30),
//             "evening" => new TimeOnly(17, 0),
//             "before_breakfast" => new TimeOnly(6, 30),
//             "before_lunch" => new TimeOnly(11, 30),
//             "after_lunch" => new TimeOnly(13, 30),
//             "before_dinner" => new TimeOnly(17, 30),
//             "after_dinner" => new TimeOnly(20, 0),
//             "before_sleep" => new TimeOnly(22, 30),
//             _ => new TimeOnly(8, 0), // default fallback
//         };
//     }
//     
//     private PatientCreatedProfileIntegrationEvent MapToPatientCreatedProfileIntegrationEvent(PatientProfile patientProfile)
//     {
//         return new PatientCreatedProfileIntegrationEvent
//             { UserId = patientProfile.UserId };
//     }
// }
