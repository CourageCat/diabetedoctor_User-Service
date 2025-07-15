using static UserService.Contract.Services.Doctors.Filters.Filter;
using UserService.Contract.Services.Doctors.Responses;

namespace UserService.Contract.Services.Doctors.Queries;

public record GetAllDoctorsByStaffQuery : IQuery<Success<PagedResult<DoctorResponse>>>
{
    public int PageIndex { get; init; }
    public int PageSize { get; init; }
    public DoctorFilter Filter { get; init; } = null!;
    public SortType SortType { get; init; }
    public bool IsSortAsc  { get; init; }
}