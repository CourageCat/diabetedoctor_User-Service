using UserService.Contract.Common.DomainErrors;
using UserService.Contract.Services.Hospitals.Filteres;
using UserService.Contract.Services.Hospitals.Queries;
using UserService.Contract.Services.Hospitals.Responses;

namespace UserService.Application.UseCases.V1.Queries.Hospitals;

public sealed class GetAllHospitalsByAdminQueryHandler(ApplicationDbContext context) : IQueryHandler<GetAllHospitalsByAdminQuery, Success<OffsetPagedResult<HospitalResponse>>>
{
    public async Task<Result<Success<OffsetPagedResult<HospitalResponse>>>> Handle(GetAllHospitalsByAdminQuery request, CancellationToken cancellationToken)
    {
        var staffFound = await context.AdminProfiles.Where(admin => admin.UserId == request.AdminId && admin.IsDeleted == false).FirstOrDefaultAsync(cancellationToken: cancellationToken);
        if (staffFound is null)
        {
            return Result.Failure<Success<OffsetPagedResult<HospitalResponse>>>(AdminErrors
                .AdminNotFound);
        }
        
        var hospitalQuery = context.HospitalProfiles
            .AsSplitQuery();
        hospitalQuery = ApplyFilter(hospitalQuery, request.Filter, staffFound.Id);
        
        var totalCount = await hospitalQuery.CountAsync(cancellationToken: cancellationToken);
        if (totalCount == 0)
        {
            var emptyResult = OffsetPagedResult<HospitalResponse>.CreateEmpty(request.Pagination.PageIndex, request.Pagination.PageSize);
            return Result.Success(new Success<OffsetPagedResult<HospitalResponse>>(
                HospitalMessages.GetAllHospitalsSuccessfully.GetMessage().Code,
                HospitalMessages.GetAllHospitalsSuccessfully.GetMessage().Message, 
                emptyResult));
        }
        
        hospitalQuery = ApplySorting(hospitalQuery, request.Filter);
        var hospitalQueryProjection = ApplyProjection(hospitalQuery);
        
        var result = await OffsetPagedResult<HospitalResponse>.CreateAsync(hospitalQueryProjection, request.Pagination.PageIndex, request.Pagination.PageSize, totalCount);
        return Result.Success(new Success<OffsetPagedResult<HospitalResponse>>(
            HospitalMessages.GetAllHospitalsSuccessfully.GetMessage().Code,
            HospitalMessages.GetAllHospitalsSuccessfully.GetMessage().Message,
            result));
    }
    
    private IQueryable<HospitalProfile> ApplyFilter(IQueryable<HospitalProfile> query, GetAllHospitalsByAdminFilter filter, Guid adminId)
    {
        // Always filter out deleted hospitals
        query = query.Where(x => 
            x.AdminProfileId == adminId
            && x.IsDeleted == false);

        // Search by name or introduction
        if (!string.IsNullOrEmpty(filter.Search))
        {
            query = query.Where(x =>
                x.Name.ToLower().Contains(filter.Search.ToLower()) 
                || x.Introduction.Contains(filter.Search));
        }
        
        return query;
    }
    
    private IQueryable<HospitalProfile> ApplySorting(IQueryable<HospitalProfile> query, GetAllHospitalsByAdminFilter filter)
    {
        var isAsc = filter.SortDirection == SortDirectionEnum.Asc;
        query = filter.SortBy.ToLower() switch
        {
            "date" => isAsc 
                ? query.OrderBy(x => x.CreatedDate).ThenByDescending(x => x.Id) 
                : query.OrderByDescending(x => x.CreatedDate).ThenByDescending(x => x.Id),
            _ => isAsc
                ? query.OrderBy(x => x.Name).ThenByDescending(x => x.Id)
                : query.OrderByDescending(x => x.Name).ThenByDescending(x => x.Id),
        };

        return query;
    }
    
    private IQueryable<HospitalResponse> ApplyProjection(IQueryable<HospitalProfile> query)
    {
        return query
            .Select(hospital => new HospitalResponse()
            {
                Id = hospital.Id.ToString(),
                Name = hospital.Name,
                Email = hospital.Email,
                PhoneNumber = hospital.PhoneNumber,
                Website =  hospital.Website,
                Address = hospital.Address,
                Thumbnail = hospital.Thumbnail.Url,
                CreatedDate = hospital.CreatedDate,
            });
    }
}