// using System.Text;
// using System.Text.Json;
// using System.Text.Json.Serialization;
// using Microsoft.AspNetCore.Http;
// using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
// using UserService.Application.Helper;
// using UserService.Contract.Common.DomainErrors;
// using UserService.Contract.Infrastructure;
// using UserService.Contract.Services.Patients.Commands;
// using UserService.Contract.Services.Patients.Responses;
//
// namespace UserService.Application.UseCases.V1.Commands.Patients;
//
// public sealed class UpdateAiNoteCommandHandler : ICommandHandler<UpdateAiNoteCommand, Success>
// {
//     private readonly IRepositoryBase<HealthRecord, Guid> _healthRecordRepository;
//     private readonly IRepositoryBase<UserInfo, Guid> _userInfoRepository;
//     private readonly IAiService _aiService;
//     private readonly IUnitOfWork _unitOfWork;
//
//     public UpdateAiNoteCommandHandler(IRepositoryBase<HealthRecord, Guid> healthRecordRepository,
//         IRepositoryBase<UserInfo, Guid> userInfoRepository, IAiService aiService, IUnitOfWork unitOfWork)
//     {
//         _healthRecordRepository = healthRecordRepository;
//         _userInfoRepository = userInfoRepository;
//         _aiService = aiService;
//         _unitOfWork = unitOfWork;
//     }
//
//     public async Task<Result<Success>> Handle(UpdateAiNoteCommand command, CancellationToken cancellationToken)
//     {
//         var userFound = await _userInfoRepository.AnyAsync(u => u.Id == command.UserId, cancellationToken);
//         if (!userFound)
//         {
//             return FailureFromMessage(PatientErrors.ProfileNotExist);
//         }
//
//         var healthRecordFound =
//             await _healthRecordRepository.FindSingleAsync(hr => hr.Id == command.HealthRecordId, cancellationToken);
//         if (healthRecordFound is null)
//         {
//             return FailureFromMessage(HealthRecordErrors.HealthRecordNotFound);
//         }
//
//         var request = HandleGenerateAINote(healthRecordFound);
//
//         var json = JsonSerializer.Serialize(request,
//             new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
//         var content = new StringContent(json, Encoding.UTF8, "application/json");
//
//         var prompt = AiPromptExtension.BuildPromptAiNote(healthRecordFound); 
//         
//         var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);
//
//         var measurementNoteDto = JsonSerializer.Deserialize<MeasurementNoteResponseDto>(responseContent,
//             new JsonSerializerOptions
//             {
//                 PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
//                 PropertyNameCaseInsensitive = true,
//                 Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }
//             });
//
//         existingHealthRecord.UpdateAiNote(measurementNoteDto.FeedBack);
//         healthRecordRepo.Update(existingHealthRecord);
//     }
//
//     private object HandleGenerateAINote(HealthRecord healthRecord)
//     {
//         var recordValue = healthRecord.RecordValue;
//         string measurementType = "";
//         string value = "";
//         string context = "";
//         string time = healthRecord.MeasuredAt.Hour.ToString();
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
//
//         var request = new
//         {
//             patientId = healthRecord.Id,
//             measurementType,
//             value,
//             time,
//             context,
//             note
//         };
//
//         return request;
//     }
//
//     private static Result<Success> FailureFromMessage(Error error)
//     {
//         return Result.Failure<Success>(error);
//     }
// }