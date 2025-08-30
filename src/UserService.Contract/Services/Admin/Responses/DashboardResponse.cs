
using UserService.Contract.DTOs.Dashboard;

namespace UserService.Contract.Services.Admin.Responses;

public record DashboardResponse
{
    public int NumberOfPatients { get; init; }
    public int NumberOfHospitals { get; init; }
    public ServicePackageDto? MostSoldPackage { get; init; } = null!;
}