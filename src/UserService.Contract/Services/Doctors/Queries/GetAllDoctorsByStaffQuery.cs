using UserService.Contract.Common.Pagination;
using UserService.Contract.Services.Doctors.Filters;
using UserService.Contract.Services.Doctors.Responses;

namespace UserService.Contract.Services.Doctors.Queries;

public record GetAllDoctorsByStaffQuery : IQuery<Success<PagedResult<DoctorResponse>>>
{
    public Guid HospitalStaffId { get; init; }
    public OffsetPaginationRequest Pagination { get; init; } = null!;
    public GetAllDoctorsByStaffFilters Filters { get; init; } = null!;
}