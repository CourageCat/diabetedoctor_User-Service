using System.Text;
using UserService.Contract.Services.Moderators.Responses;
using UserService.Contract.Services.PackageTypes.Filters;
using UserService.Contract.Services.PackageTypes.Queries;
using UserService.Contract.Services.PackageTypes.Responses;

namespace UserService.Application.UseCases.V1.Queries.PackageTypes;

public sealed class GetAllPackageTypesQueryHandler(ApplicationDbContext context) : IQueryHandler<GetAllPackageTypesQuery, Success<CursorPagedResult<PackageTypeResponse>>>
{
    public async Task<Result<Success<CursorPagedResult<PackageTypeResponse>>>> Handle(GetAllPackageTypesQuery query, CancellationToken cancellationToken)
    {
        var packageTypeQuery = context.PackageTypes
            .AsSplitQuery();
        var cursorValues = new List<string>();
        if (query.Pagination.Cursor != null)
        {
            var decoded = Encoding.UTF8.GetString(Convert.FromBase64String(query.Pagination.Cursor));
            cursorValues.AddRange(decoded.Split('|').ToList());
        }

        packageTypeQuery = ApplyFilter(packageTypeQuery, query.Filters, cursorValues);
        packageTypeQuery = ApplySorting(packageTypeQuery, query.Filters);
        var packageTypeFoundAfterPagination = await packageTypeQuery.Take(query.Pagination.PageSize + 1).ToListAsync(cancellationToken);
        var hasNext = packageTypeFoundAfterPagination.Count > query.Pagination.PageSize;
        var nextCursor = "";
        if (hasNext)
        {
            packageTypeFoundAfterPagination.RemoveRange(query.Pagination.PageSize, packageTypeFoundAfterPagination.Count - query.Pagination.PageSize);
            var lastDoctor = packageTypeFoundAfterPagination.ToList()[^1];
            nextCursor = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{GetSortCursorValue(lastDoctor, query.Filters.SortBy)}|{lastDoctor.Id}"));
        }
        var packageTypeProjection = ApplyProjection(packageTypeFoundAfterPagination).ToList();
        var result = CursorPagedResult<PackageTypeResponse>.Create(packageTypeProjection, query.Pagination.PageSize, nextCursor, hasNext);
        return Result.Success(new Success<CursorPagedResult<PackageTypeResponse>>(
            PackageTypeMessages.GetAllPackageTypesSuccessfully.GetMessage().Code,
            PackageTypeMessages.GetAllPackageTypesSuccessfully.GetMessage().Message,
            result));
    }

    private IQueryable<PackageType> ApplyFilter(IQueryable<PackageType> query, GetAllPackageTypesFilter filter, List<string> cursorValues)
    {
        // Always filter out deleted packageTypes
        query = query.Where(x =>
            x.IsDeleted == false);

        // Filter Cursor
        var isAsc = filter.SortDirection == SortDirectionEnum.Asc;
        if (cursorValues.Count != 0)
        {
            var isParseSecondCursorValueSuccess = Guid.TryParse(cursorValues[1], out Guid idInCursor);
            if (isParseSecondCursorValueSuccess)
            {
                if (filter.SortBy.ToLower().Equals("createdDate"))
                {
                    var isParseFirstCursorValueSuccess =
                        DateTime.TryParse(cursorValues[0], out DateTime createdDateInCursor);
                    if (isParseFirstCursorValueSuccess)
                    {
                        if (isAsc)
                        {
                            query = query.Where(x =>
                                x.CreatedDate > createdDateInCursor ||
                                (x.CreatedDate == createdDateInCursor && x.Id > idInCursor));
                        }
                        else
                        {
                            query = query.Where(x =>
                                x.CreatedDate < createdDateInCursor ||
                                (x.CreatedDate == createdDateInCursor && x.Id < idInCursor));
                        }
                    }
                }
                else
                {
                    if (isAsc)
                    {
                        query = query.Where(x =>
                            x.Name.CompareTo(cursorValues[0]) > 0 ||
                            (x.Name.Equals(cursorValues[0]) && x.Id > idInCursor));
                    }
                    else
                    {
                        query = query.Where(x =>
                            x.Name.CompareTo(cursorValues[0]) < 0 ||
                            (x.Name.Equals(cursorValues[0]) && x.Id > idInCursor));
                    }
                }
            }
        }

        // Search by name or introduction
        if (!string.IsNullOrEmpty(filter.Search))
        {
            query = query.Where(x =>
                x.Name.ToLower().Contains(filter.Search.ToLower()) || x.Description.ToLower().Contains(filter.Search.ToLower()));
        }
        
        return query;
    }

    private IQueryable<PackageType> ApplySorting(IQueryable<PackageType> query, GetAllPackageTypesFilter filter)
    {
        var isAsc = filter.SortDirection == SortDirectionEnum.Asc;
        query = filter.SortBy switch
        {
            "createdDate" => isAsc
                ? query.OrderBy(x => x.CreatedDate).ThenByDescending(x => x.Id)
                : query.OrderByDescending(x => x.CreatedDate).ThenByDescending(x => x.Id),
            _ => isAsc
                ? query.OrderBy(x => x.Name).ThenByDescending(x => x.Id)
                : query.OrderByDescending(x => x.Name).ThenByDescending(x => x.Id),
        };

        return query;
    }

    private IEnumerable<PackageTypeResponse> ApplyProjection(IEnumerable<PackageType> packageTypes)
    {
        return packageTypes
            .Select(packageType => new PackageTypeResponse
            {
                Id = packageType.Id.ToString(),
                Name = packageType.Name,
                CreatedDate = packageType.CreatedDate!.Value,
            });
    }
    
    private string GetSortCursorValue(PackageType packageType, string sortBy)
    {
        var result = sortBy switch
        {
            "createdDate" => packageType.CreatedDate.ToString()!,
            _ => packageType.Name,
        };
        return result;
    }
    
    private static Result<Success<CursorPagedResult<PackageTypeResponse>>> FailureFromMessage(Error error)
    {
        return Result.Failure<Success<CursorPagedResult<PackageTypeResponse>>>(error);
    }
}