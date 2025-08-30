using UserService.Contract.Services.Admin.Responses;

namespace UserService.Contract.Services.Admin.Queries;

public record GetDashboardQuery : IQuery<Success<DashboardResponse>>
{
    public Guid AdminId { get; init; }
}