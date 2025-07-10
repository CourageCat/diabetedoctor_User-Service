using MediaService.Contract.Common.DomainErrors;
using UserService.Contract.Services.Patients.Queries;
using UserService.Contract.Services.Patients.Responses;

namespace UserService.Application.UseCases.V1.Queries.Patients;

public sealed class GetPatientProfileQueryHandler(ApplicationDbContext context)
    : IQueryHandler<GetPatientProfileQuery, Success<PatientProfileResponse>>
{
    public async Task<Result<Success<PatientProfileResponse>>> Handle(GetPatientProfileQuery request,
        CancellationToken cancellationToken)
    {
        var userFound =
            await context.UserInfos.FirstOrDefaultAsync(user => user.Id == request.UserId, cancellationToken);
        if (userFound is null)
        {
            return Result.Failure<Success<PatientProfileResponse>>(PatientErrors.ProfileNotExist);
        }
        var patientFound = await context.PatientProfiles.FirstOrDefaultAsync(p => p.UserId == request.UserId, cancellationToken);
        if (patientFound is null)
        {
            return Result.Failure<Success<PatientProfileResponse>>(PatientErrors.ProfileNotExist);
        }

        var diagnosisInfo = new DiagnosisInfoDto
        {
            DiagnosisRecency = patientFound.DiagnosisInfo.DiagnosisRecency.ToEnum<DiagnosisRecencyType, DiagnosisRecencyEnum>(),
            Year = patientFound.DiagnosisInfo.Year
        };

        var diabetesCondition = new DiabetesConditionDto
        {
            DiabetesType = patientFound.DiabetesCondition.DiabetesType.ToEnum<DiabetesType, DiabetesEnum>(),
            Type2TreatmentMethod = patientFound.DiabetesCondition.Type2TreatmentMethod
                .ToEnumNullable<TreatmentMethodType, TreatmentMethodEnum>(),
            ControlLevel = patientFound.DiabetesCondition.ControlLevel
                .ToEnumNullable<ControlLevelType, ControlLevelEnum>(),
            InsulinFrequency = patientFound.DiabetesCondition.InsulinFrequency
                .ToEnumNullable<InsulinInjectionFrequencyType, InsulinInjectionFrequencyEnum>(),
            HasComplications = patientFound.DiabetesCondition.HasComplications,
            Complications = patientFound.DiabetesCondition.Complications
                .Select(complication => complication.ToEnum<ComplicationType, ComplicationEnum>()).ToList(),
            OtherComplicationDescription = patientFound.DiabetesCondition.OtherComplicationDescription,
            ExerciseFrequency = patientFound.DiabetesCondition.ExerciseFrequency
                .ToEnumNullable<ExerciseFrequencyType, ExerciseFrequencyEnum>(),
            EatingHabit = patientFound.DiabetesCondition.EatingHabit.ToEnumNullable<EatingHabitType, EatingHabitEnum>(),
            UsesAlcoholOrTobacco = patientFound.DiabetesCondition.UsesAlcoholOrTobacco
        };
        

        var result = new PatientProfileResponse
        {
            PhoneNumber = userFound.PhoneNumber ?? string.Empty,
            Avatar = userFound.Avatar.Url,
            FullName = userFound.DisplayName,
            DateOfBirth = userFound.DateOfBirth,
            Gender = userFound.Gender.ToEnum<GenderType, GenderEnum>(),
            DiabetesType = patientFound.DiabetesType.ToEnum<DiabetesType, DiabetesEnum>(),
            DiagnosisInfo = diagnosisInfo,
            DiabetesCondition = diabetesCondition,
            MedicalHistories = patientFound.MedicalHistories.Select(medicalHistory => medicalHistory.ToEnum<MedicalHistoryForDiabetesType, MedicalHistoryForDiabetesEnum>()),
        };
        return Result.Success(new Success<PatientProfileResponse>(PatientMessages.GetPatientProfileSuccessfully.GetMessage().Code, PatientMessages.GetPatientProfileSuccessfully.GetMessage().Message, result));
    }
}