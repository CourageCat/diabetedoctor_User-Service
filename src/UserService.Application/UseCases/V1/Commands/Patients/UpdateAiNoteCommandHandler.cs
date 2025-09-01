// using System.Net.Http.Json;
// using System.Text.Json;
// using System.Text.Json.Serialization;
// using Microsoft.Extensions.Logging;
// using Microsoft.Extensions.Options;
// using UserService.Application.Helper;
// using UserService.Application.UseCases.V1.Events;
// using UserService.Contract.Common.DomainErrors;
// using UserService.Contract.DTOs.HealthRecord;
// using UserService.Contract.Infrastructure;
// using UserService.Contract.Services.Patients.Commands;
// using UserService.Contract.Settings;
// using HealthRecordDto = UserService.Contract.DTOs.HealthRecordDto;
//
// namespace UserService.Application.UseCases.V1.Commands.Patients;
//
// public sealed class UpdateAiNoteCommandHandler : ICommandHandler<UpdateAiNoteCommand, Success>
// {
//     private readonly IBackgroundTaskQueue _taskQueue;
//     private readonly IServiceScopeFactory _scopeFactory;
//     private readonly IRepositoryBase<HealthRecord, Guid> _healthRecordRepository;
//     private readonly IRepositoryBase<PatientProfile, Guid> _patientProfileRepository;
//     private readonly IAiService _aiService;
//     private readonly ILogger<UpdateAiNoteCommandHandler> _logger;
//     private AiServiceSettings _aiServiceSettings;
//
//
//     public UpdateAiNoteCommandHandler(IBackgroundTaskQueue taskQueue, IServiceScopeFactory scopeFactory,
//         IRepositoryBase<HealthRecord, Guid> healthRecordRepository,
//         IRepositoryBase<PatientProfile, Guid> patientProfileRepository, IAiService aiService,
//         IOptions<AiServiceSettings> aiServiceConfigs, ILogger<UpdateAiNoteCommandHandler> logger)
//     {
//         _taskQueue = taskQueue;
//         _scopeFactory = scopeFactory;
//         _healthRecordRepository = healthRecordRepository;
//         _patientProfileRepository = patientProfileRepository;
//         _aiService = aiService;
//         _logger = logger;
//         _aiServiceSettings = aiServiceConfigs.Value;
//     }
//
//     public async Task<Result<Success>> Handle(UpdateAiNoteCommand command, CancellationToken cancellationToken)
//     {
//         var patientFound =
//             await _patientProfileRepository.FindSingleAsync(p => p.UserId == command.UserId, true, cancellationToken);
//         if (patientFound is null)
//         {
//             return FailureFromMessage(PatientErrors.ProfileNotExist);
//         }
//
//         var healthRecordFound =
//             await _healthRecordRepository.FindSingleAsync(hr => hr.Id == command.HealthRecordId, true,
//                 cancellationToken);
//         if (healthRecordFound is null)
//         {
//             return FailureFromMessage(HealthRecordErrors.HealthRecordNotFound);
//         }
//
//         if (healthRecordFound.PatientProfileId != patientFound.Id)
//         {
//             return FailureFromMessage(HealthRecordErrors.HealthRecordNotBelongToUser);
//         }
//
//         // Send Health Record Data to Ai Service
//         _taskQueue.QueueBackgroundWorkItem(async token =>
//         {
//             using var scope = _scopeFactory.CreateScope();
//
//             try
//             {
//                 var healthRecordTask = SendHealthRecordDataToAiService()
//             }
//             catch (Exception ex)
//             {
//                 _logger.LogError(ex,
//                     "Failed to generate care plan in background for PatientProfileId: {PatientProfileId}",
//                     @event.PatientProfile);
//             }
//         });
//
//         var request = HandleGenerateAiNote(healthRecordFound);
//
//         var prompt = AiPromptExtension.BuildPromptAiNote(request);
//
//         var aiNote = await _aiService.GenerateContentAsync(prompt, cancellationToken);
//
//         if (aiNote is null)
//         {
//             return FailureFromMessage(HealthRecordErrors.GenerateAiNoteFailed);
//         }
//
//         healthRecordFound.UpdateAiNote(aiNote);
//
//         return Result.Success(new Success(HealthRecordMessages.UpdateAiNoteSuccessfully.GetMessage(
//         ).Code, HealthRecordMessages.UpdateAiNoteSuccessfully.GetMessage().Message));
//     }
//
//     private RequestForAiNoteDto HandleGenerateAiNote(HealthRecord healthRecord)
//     {
//         var recordValue = healthRecord.RecordValue;
//         string measurementType = "";
//         string value = "";
//         string context = "";
//         string time = DateTimeHelper.ToLocalTime(NationEnum.VietNam, healthRecord.MeasuredAt).ToString("HH:mm");
//         string note = healthRecord.PersonNote ?? "";
//
//         if (recordValue is BloodGlucoseValue bg)
//         {
//             measurementType = "Blood Glucose";
//             value = $"{bg.Value} {bg.Unit}";
//             context = bg.MeasureTimeType.ToString(); // ví dụ: Fasting, BeforeMeal,...
//         }
//         else if (recordValue is BloodPressureValue bp)
//         {
//             measurementType = "Blood Pressure";
//             value = $"{bp.Systolic}/{bp.Diastolic} {bp.Unit}";
//         }
//         else if (recordValue is HeightValue h)
//         {
//             measurementType = "Height";
//             value = $"{h.Value} {h.Unit}";
//         }
//         else if (recordValue is WeightValue w)
//         {
//             measurementType = "Weight";
//             value = $"{w.Value} {w.Unit}";
//         }
//         else if (recordValue is HbA1cValue hba1c)
//         {
//             measurementType = "HbA1c";
//             value = $"{hba1c.Value} {hba1c.Unit}";
//         }
//         else if (recordValue is BmiValue bmi)
//         {
//             measurementType = "Bmi";
//             value = $"{bmi.Bmi} {bmi.BmiUnit}";
//         }
//
//         var request = new RequestForAiNoteDto
//         {
//             MeasurementType = measurementType,
//             Value = value,
//             Time = time,
//             Context = context,
//             Note = note
//         };
//
//         return request;
//     }
//
//     private static Result<Success> FailureFromMessage(Error error)
//     {
//         return Result.Failure<Success>(error);
//     }
//
//     private async Task SendHealthRecordDataToAiService(HealthRecord healthRecord, Guid userId, CancellationToken  cancellationToken)
//     {
//         List<HealthRecordForAiServiceDto> requests = new();
//
//         switch (healthRecord.RecordType)
//         {
//             case RecordType.Bmi:
//             {
//                 var bmi = (BmiValue)healthRecord.RecordValue;
//                 requests.Add(new HealthRecordForAiServiceDto
//                 {
//                     UserId = userId.ToString(),
//                     PatientId = healthRecord.PatientProfileId.ToString(),
//                     Type = healthRecord.RecordType.ToEnum<RecordType, RecordEnum>().GetDescription(),
//                     Unit = bmi.BmiUnit,
//                     SubType = null,
//                     Value = bmi.Bmi
//                 });
//                 break;
//             }
//             case RecordType.BloodGlucose:
//             {
//                 var glucose = (BloodGlucoseValue)healthRecord.RecordValue;
//                 requests.Add(new HealthRecordForAiServiceDto
//                 {
//                     UserId = userId.ToString(),
//                     PatientId = healthRecord.PatientProfileId.ToString(),
//                     Type = healthRecord.RecordType.ToEnum<RecordType, RecordEnum>().GetDescription(),
//                     Unit = glucose.Unit,
//                     SubType = null,
//                     Value = glucose.Value
//                 });
//                 break;
//             }
//             case RecordType.BloodPressure:
//             {
//                 var bp = (BloodPressureValue)healthRecord.RecordValue;
//                 // Tâm trương
//                 requests.Add(new HealthRecordForAiServiceDto
//                 {
//                     UserId = userId.ToString(),
//                     PatientId = healthRecord.PatientProfileId.ToString(),
//                     Type = healthRecord.RecordType.ToEnum<RecordType, RecordEnum>().GetDescription(),
//                     Unit = bp.Unit,
//                     SubType = "Tâm trương",
//                     Value = bp.Diastolic
//                 });
//                 // Tâm thu
//                 requests.Add(new HealthRecordForAiServiceDto
//                 {
//                     UserId = userId.ToString(),
//                     PatientId = healthRecord.PatientProfileId.ToString(),
//                     Type = healthRecord.RecordType.ToEnum<RecordType, RecordEnum>().GetDescription(),
//                     Unit = bp.Unit,
//                     SubType = "Tâm thu",
//                     Value = bp.Systolic
//                 });
//                 break;
//             }
//         }
//         // Tạo options cho snake_case
//         var options = new JsonSerializerOptions
//         {
//             PropertyNamingPolicy = new SnakeCaseNamingPolicy(),
//             DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
//         };
//         using var client = new HttpClient();
//         if (healthRecord.RecordType == RecordType.BloodPressure)
//         {
//             var responseDiastolicInAiService = await client.PostAsJsonAsync(
//                 $"{_aiServiceSettings.Url}/api/v1/users/health-records",
//                 requests[0],
//                 options, // Gửi JSON với snake_case
//                 cancellationToken
//             );
//             // Nếu API là POST JSON
//             responseDiastolicInAiService.EnsureSuccessStatusCode();  
//             var responseSystolicInAiService = await client.PostAsJsonAsync(
//                 $"{_aiServiceSettings.Url}/api/v1/users/health-records",
//                 requests[1],
//                 options, // Gửi JSON với snake_case
//                 cancellationToken
//             );
//             // Nếu API là POST JSON
//             responseSystolicInAiService.EnsureSuccessStatusCode();  
//         }
//         else
//         {
//             var responseCreatedProfileInAiService = await client.PostAsJsonAsync(
//                 $"{_aiServiceSettings.Url}/api/v1/users/health-records",
//                 requests[0],
//                 options, // Gửi JSON với snake_case
//                 cancellationToken
//             );
//             // Nếu API là POST JSON
//             responseCreatedProfileInAiService.EnsureSuccessStatusCode();
//         }
//     }
//     
//     public class SnakeCaseNamingPolicy : JsonNamingPolicy
//     {
//         public override string ConvertName(string name)
//         {
//             if (string.IsNullOrEmpty(name)) return name;
//
//             var builder = new System.Text.StringBuilder();
//             for (int i = 0; i < name.Length; i++)
//             {
//                 var c = name[i];
//                 if (char.IsUpper(c))
//                 {
//                     if (i > 0) builder.Append('_');
//                     builder.Append(char.ToLower(c));
//                 }
//                 else
//                 {
//                     builder.Append(c);
//                 }
//             }
//             return builder.ToString();
//         }
//     }
// }