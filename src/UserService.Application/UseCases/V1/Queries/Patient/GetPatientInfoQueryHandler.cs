using UserService.Contract.Services.Patient.Queries;
using UserService.Contract.Services.Patient.Responses;

namespace UserService.Application.UseCases.V1.Queries.Patient;

public sealed class GetPatientInfoQueryHandler
    : IQueryHandler<GetPatientInfoQuery, Success<GetPatientInfoResponse>>
{
    private readonly ApplicationDbContext _context;

    public GetPatientInfoQueryHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Success<GetPatientInfoResponse>>> Handle(GetPatientInfoQuery query, CancellationToken cancellationToken)
    {
        var patientDto = await ValidatePatientExistAsync(query);

        var response = new GetPatientInfoResponse(patientDto);

        return Result.Success(new Success<GetPatientInfoResponse>(PatientMessages.GetPatientSuccessfully.GetMessage().Code,
            PatientMessages.GetPatientSuccessfully.GetMessage().Message, response));
    }

    private async Task<PatientDto> ValidatePatientExistAsync(GetPatientInfoQuery query)
    {
        var patient = await _context.Patients
        .AsNoTracking()
        .Where(x => x.UserId == query.UserId)
        .Include(x => x.User)
        .Select(x => new
        {
            x.Id,
            UserId = x.User.Id,
            x.User.FullName,
            AvatarUrl = x.User.Avatar.PublicUrl,
            x.DiabetesType,
            x.DateOfBirth,
            x.Gender,
            x.Weight,
            x.Height,
            x.BloodType,
        })
        .FirstOrDefaultAsync();

        if (patient == null) throw new PatientExceptions.PatientNotFoundException();

        var genderDto = GenderTypeMapper.ToDto(patient.Gender.Value);
        var bloodTypeDto = BloodTypeMapper.ToDto(patient.BloodType.Value);
        var diabetesTypeDto = DiabetesTypeMapper.ToDto(patient.DiabetesType.Value);
        var avatarUrl = patient.AvatarUrl;
        var patientDto = new PatientDto
        (
            Id: patient.Id,
            Gender: genderDto,
            BloodType: bloodTypeDto,
            DiabetesType: diabetesTypeDto,
            Weight: patient.Weight,
            Height: patient.Height,
            UserId: patient.UserId,
            DateOfBirth: patient.DateOfBirth,
            User: new UserDto(Id: patient.Id, FullName: patient.FullName, Avatar: new ImageDto(avatarUrl))
        );

        return patientDto;
    }
}

