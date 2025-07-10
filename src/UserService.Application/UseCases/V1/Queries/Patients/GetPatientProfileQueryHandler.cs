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

        var result = new PatientProfileResponse
        {
            PhoneNumber = userFound.PhoneNumber ?? string.Empty,
            Avatar = userFound.Avatar.Url,
            FullName = userFound.DisplayName,
            DateOfBirth = userFound.DateOfBirth,
            Gender = userFound.Gender.ToString(),
            DiabetesType = patientFound.DiabetesType.ToString(),
            DiagnosisInfo = patientFound.DiagnosisInfo.ToString() ?? string.Empty,
            DiabetesCondition = patientFound.DiabetesCondition.ToString() ?? string.Empty,
            MedicalHistories = patientFound.MedicalHistories.Select(patient => patient.ToString()),
        };
        return Result.Success(new Success<PatientProfileResponse>(PatientMessages.GetPatientProfileSuccessfully.GetMessage().Code, PatientMessages.GetPatientProfileSuccessfully.GetMessage().Message, result));
    }
}