using UserService.Contract.Services.Patient.Queries;
using UserService.Contract.Services.Patient.Responses;

namespace UserService.Application.UseCases.V1.Queries.Patient;

public sealed class GetMyPatientInfoQueryHandler
    : IQueryHandler<GetMyPatientInfoQuery, Success<GetPatientInfoResponse>>
{
    private readonly ApplicationDbContext _context;

    public GetMyPatientInfoQueryHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Success<GetPatientInfoResponse>>> Handle(GetMyPatientInfoQuery query, CancellationToken cancellationToken)
    {
        var patientDto = await ValidatePatientExistAsync(query);

        var response = new GetPatientInfoResponse(patientDto);

        return Result.Success(new Success<GetPatientInfoResponse>(PatientMessages.GetPatientSuccessfully.GetMessage().Code,
            PatientMessages.GetPatientSuccessfully.GetMessage().Message, response));
    }

    private async Task<PatientDto> ValidatePatientExistAsync(GetMyPatientInfoQuery query)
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
            x.User.Avatar.PublicUrl,
            x.Gender,
            x.Weight,
            x.Height,
            x.BloodType,
        })
        .FirstOrDefaultAsync();

        if (patient == null) throw new PatientExceptions.PatientNotFoundException();

        var genderDto = GenderTypeMapper.ToDto(patient.Gender.Value);
        var bloodTypeDto = BloodTypeMapper.ToDto(patient.BloodType.Value);
        var patientDto = new PatientDto
        (
            Id: patient.Id,
            Gender: genderDto,
            BloodType: bloodTypeDto,
            Weight: patient.Weight,
            Height: patient.Height,
            UserId: patient.UserId,
            User: new UserDto(Id: patient.Id, FullName: patient.FullName, Avatar: new ImageDto(patient.PublicUrl))
        );

        return patientDto;
    }
}

