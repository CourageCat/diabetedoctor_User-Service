using UserService.Contract.Common.DomainErrors;
using UserService.Contract.DTOs.Dashboard;
using UserService.Contract.Services.Admin.Queries;
using UserService.Contract.Services.Admin.Responses;

namespace UserService.Application.UseCases.V1.Queries.Admin;

public sealed class GetDashboardQueryHandler(ApplicationDbContext context) :  IQueryHandler<GetDashboardQuery, Success<DashboardResponse>>
{
    public async Task<Result<Success<DashboardResponse>>> Handle(GetDashboardQuery request,
        CancellationToken cancellationToken)
    {
        var adminFound =
            await context.AdminProfiles.FirstOrDefaultAsync(admin => admin.UserId == request.AdminId,
                cancellationToken);
        if (adminFound is null)
        {
            return Result.Failure<Success<DashboardResponse>>(AdminErrors.AdminNotFound);
        }

        var numberOfPatients = await context.PatientProfiles.CountAsync(cancellationToken);
        var numberOfHospitals = await context.HospitalProfiles.CountAsync(cancellationToken);
        var mostSoldPackage = await context.UserPackages
            .GroupBy(p => p.ServicePackageId)
            .Select(g => new
            {
                ServicePackageId = g.Key,
                Count = g.Count()
            })
            .OrderByDescending(x => x.Count)
            .FirstOrDefaultAsync(cancellationToken);
        ServicePackageDto? mostSoldPackageDto = null;
        if (mostSoldPackage is not null)
        {
            var mostSoldPackageFound =
                await context.ServicePackages.FirstOrDefaultAsync(s => s.Id == mostSoldPackage.ServicePackageId,
                    cancellationToken);
            if (mostSoldPackageFound is not null)
            {
                mostSoldPackageDto = new ServicePackageDto
                {
                    Id = mostSoldPackageFound.Id.ToString(),
                    Name = mostSoldPackageFound.Name,
                    NumberOfSelling = mostSoldPackage.Count,
                };
            }
        }

        var result = new DashboardResponse()
        {
            NumberOfPatients = numberOfPatients,
            NumberOfHospitals = numberOfHospitals,
            MostSoldPackage = mostSoldPackageDto
        };
        return Result.Success(new Success<DashboardResponse>(AdminMessages.GetDashboardSuccessfully.GetMessage().Code,
            AdminMessages.GetDashboardSuccessfully.GetMessage().Message, result));
    }
}