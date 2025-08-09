using UserService.Contract.Common.Pagination;
using UserService.Contract.Services.Moderators.Filters;
using UserService.Contract.Services.Moderators.Responses;
using UserService.Contract.Services.PackageTypes.Filters;
using UserService.Contract.Services.PackageTypes.Responses;

namespace UserService.Contract.Services.PackageTypes.Queries;

public record GetAllPackageTypesQuery : IQuery<Success<CursorPagedResult<PackageTypeResponse>>>
{
    public CursorPaginationRequest Pagination { get; init; } = null!;
    public GetAllPackageTypesFilter Filters { get; init; } = null!;
}