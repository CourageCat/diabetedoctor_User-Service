using UserService.Contract.Services.Doctor.Queries;
using UserService.Contract.Services.Doctor.Responses;

namespace UserService.Application.UseCases.V1.Queries.Doctor;

public sealed class GetDoctorInfoQueryHandler
    : IQueryHandler<GetDoctorInfoQuery, Success<GetDoctorInfoResponse>>
{
    private readonly ApplicationDbContext _context;

    public GetDoctorInfoQueryHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Success<GetDoctorInfoResponse>>> Handle(GetDoctorInfoQuery query, CancellationToken cancellationToken)
    {
        // Kiểm tra sự tồn tại của bác sĩ và lấy thông tin bác sĩ
        var doctorDto = await ValidateDoctorExistAsync(query.UserId);

        var response = new GetDoctorInfoResponse(doctorDto);

        return Result.Success(new Success<GetDoctorInfoResponse>(
            DoctorMessages.GetDoctorSuccessfully.GetMessage().Code,
            DoctorMessages.GetDoctorSuccessfully.GetMessage().Message,
            response));
    }

    private async Task<DoctorDto> ValidateDoctorExistAsync(Guid userId)
    {
        var doctor = await _context.Doctors
            .AsNoTracking()
            .Where(x => x.UserId == userId)
            .Include(x => x.User)
            .Select(x => new
            {
                x.Id,
                UserId = x.User.Id,
                x.User.FullName,
                x.User.Avatar,
                x.YearOfExperience,
                x.Specialty,
                x.User.Avatar.PublicUrl,
                HospitalId = x.Hospital.Id,
                x.Gender,
            })
            .FirstOrDefaultAsync();

        if (doctor == null)
            throw new DoctorExceptions.DoctorNotFoundException();

        var genderDto = GenderTypeMapper.ToDto(doctor.Gender.Value);

        return new DoctorDto
        (
            Id: doctor.Id,
            Gender: genderDto,
            UserId: doctor.UserId,
            HospitalId: doctor.HospitalId,
            Specialty: doctor.Specialty,
            YearOfExperience: doctor.YearOfExperience,
            User: new UserDto(doctor.UserId, doctor.FullName, new ImageDto(doctor.Avatar.PublicUrl))
        );
    }
}