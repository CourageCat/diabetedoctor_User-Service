using UserService.Contract.Common.Pagination;
using UserService.Contract.Services.Admins.Filters;
using UserService.Contract.Services.HospitalStaffs.Responses;

namespace UserService.Contract.Services.Admins.Queries;

public record GetAllHospitalStaffsByAdminQuery : IQuery<Success<OffsetPagedResult<HospitalStaffResponse>>>
{
    public Guid AdminId { get; init; }
    public OffsetPaginationRequest Pagination { get; init; } = null!;
    public GetAllHospitalStaffsByAdminFilter Filter { get; init; } = null!;
}