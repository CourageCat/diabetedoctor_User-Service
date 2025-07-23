using UserService.Contract.Services.HospitalStaffs.Responses;

namespace UserService.Contract.Services.HospitalStaffs.Queries;

public record GetHospitalStaffByIdQuery : IQuery<Success<HospitalStaffResponse>>
{
    public Guid HospitalStaffId { get; init; }
}