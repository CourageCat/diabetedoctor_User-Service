using UserService.Contract.Common.Pagination;
using UserService.Contract.Services.Admins.Filters;
using UserService.Contract.Services.Hospitals.Responses;

namespace UserService.Contract.Services.Admins.Queries;

public record GetAllHospitalsByAdminQuery : IQuery<Success<OffsetPagedResult<HospitalResponse>>>
{
    public Guid AdminId { get; init; }
    public OffsetPaginationRequest Pagination { get; init; } = null!;
    public GetAllHospitalsByAdminFilter Filter { get; init; } = null!;
}