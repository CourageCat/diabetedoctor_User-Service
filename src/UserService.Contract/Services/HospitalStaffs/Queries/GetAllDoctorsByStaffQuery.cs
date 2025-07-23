using UserService.Contract.Common.Pagination;
using UserService.Contract.Services.Doctors.Responses;
using UserService.Contract.Services.HospitalStaffs.Filters;

namespace UserService.Contract.Services.HospitalStaffs.Queries;

public record GetAllDoctorsByStaffQuery : IQuery<Success<OffsetPagedResult<DoctorResponse>>>
{
    public Guid HospitalStaffId { get; init; }
    public OffsetPaginationRequest Pagination { get; init; } = null!;
    public GetAllDoctorsByStaffFilter Filter { get; init; } = null!;
}