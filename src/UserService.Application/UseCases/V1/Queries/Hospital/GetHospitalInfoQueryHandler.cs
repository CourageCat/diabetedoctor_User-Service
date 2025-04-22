//using UserService.Contract.Services.Hospital.Queries;
//using UserService.Contract.Services.Hospital.Responses;

//namespace UserService.Application.UseCases.V1.Queries.Hospital;

//public sealed class GetHospitalInfoQueryHandler
//    : IQueryHandler<GetHospitalInfoQuery, Success<GetHospitalInfoResponse>>
//{
//    private readonly ApplicationDbContext _context;

//    public GetHospitalInfoQueryHandler(ApplicationDbContext context)
//    {
//        _context = context;
//    }

//    public async Task<Result<Success<GetHospitalInfoResponse>>> Handle(GetHospitalInfoQuery query, CancellationToken cancellationToken)
//    {
//        var patientDto = await ValidatePatientExistAsync(query);

//        var response = new GetHospitalInfoQuery(patientDto);

//        return Result.Success(new Success<GetHospitalInfoResponse>(PatientMessages.GetPatientSuccessfully.GetMessage().Code,
//            PatientMessages.GetPatientSuccessfully.GetMessage().Message, null));
//    }

//    private async Task<HospitalDto> ValidatePatientExistAsync(GetHospitalInfoQuery query)
//    {
//        var patient = await _context.Hospitals
//        .AsNoTracking()
//        .Where(x => x.Id == query.UserId)
//        .Include(x => x.User)
//        .Select(x => new
//        {
//            x.Id,
//            UserId = x.User.Id,
//            x.User.FullName,
//            x.User.Avatar.PublicUrl,
//            x.Gender,
//            x.Weight,
//            x.Height,
//            x.BloodType,
//        })
//        .FirstOrDefaultAsync();

//        if (patient == null) throw new PatientExceptions.PatientNotFoundException();

//        var genderDto = GenderTypeMapper.ToDto(patient.Gender.Value);
//        var bloodTypeDto = BloodTypeMapper.ToDto(patient.BloodType.Value);
//        var patientDto = new PatientDto
//        (
//            Id: patient.Id,
//            Gender: genderDto,
//            BloodType: bloodTypeDto,
//            Weight: patient.Weight,
//            Height: patient.Height,
//            UserId: patient.UserId,
//            User: new UserDto(Id: patient.Id, FullName: patient.FullName, Avatar: new ImageDto(patient.PublicUrl))
//        );

//        return patientDto;
//    }
//}


