using System.Text;
using UserService.Contract.Common.DomainErrors;
using UserService.Contract.DTOs.ServicePackage;
using UserService.Contract.Services.ServicePackages.Filters;
using UserService.Contract.Services.ServicePackages.Queries;
using UserService.Contract.Services.ServicePackages.Responses;

namespace UserService.Application.UseCases.V1.Queries.ServicePackages;

public sealed class GetAllServicePackagesPurchasedQueryHandler(ApplicationDbContext context)
    : IQueryHandler<GetAllServicePackagesPurchasedQuery, Success<CursorPagedResult<ServicePackagePurchasedResponse>>>
{
    public async Task<Result<Success<CursorPagedResult<ServicePackagePurchasedResponse>>>> Handle(
        GetAllServicePackagesPurchasedQuery query, CancellationToken cancellationToken)
    {
        var servicePackagePurchasedQuery = context.UserPackages
            .Include(up => up.ServicePackage)
            .ThenInclude(sp => sp.PackageType)
            .AsSplitQuery();
        var cursorValues = new List<string>();
        if (query.Pagination.Cursor != null)
        {
            var decoded = Encoding.UTF8.GetString(Convert.FromBase64String(query.Pagination.Cursor));
            cursorValues.AddRange(decoded.Split('|').ToList());
        }

        servicePackagePurchasedQuery =
            ApplyFilter(servicePackagePurchasedQuery, query.Filters, cursorValues, query.UserId);
        servicePackagePurchasedQuery = ApplySorting(servicePackagePurchasedQuery, query.Filters);
        var servicePackagePurchasedFoundAfterPagination =
            await servicePackagePurchasedQuery.Take(query.Pagination.PageSize + 1).ToListAsync(cancellationToken);
        var hasNext = servicePackagePurchasedFoundAfterPagination.Count > query.Pagination.PageSize;
        var nextCursor = "";
        if (hasNext)
        {
            servicePackagePurchasedFoundAfterPagination.RemoveRange(query.Pagination.PageSize,
                servicePackagePurchasedFoundAfterPagination.Count - query.Pagination.PageSize);
            var lastUserPackage = servicePackagePurchasedFoundAfterPagination.ToList()[^1];
            nextCursor =
                Convert.ToBase64String(
                    Encoding.UTF8.GetBytes(
                        $"{GetSortCursorValue(lastUserPackage, query.Filters.SortBy)}|{lastUserPackage.Id}"));
        }

        var servicePackagePurchasedProjection = ApplyProjection(servicePackagePurchasedFoundAfterPagination).ToList();
        var result = CursorPagedResult<ServicePackagePurchasedResponse>.Create(servicePackagePurchasedProjection,
            query.Pagination.PageSize, nextCursor, hasNext);
        return Result.Success(new Success<CursorPagedResult<ServicePackagePurchasedResponse>>(
            ServicePackageMessages.GetAllServicePackagesPurchasedSuccessfully.GetMessage().Code,
            ServicePackageMessages.GetAllServicePackagesPurchasedSuccessfully.GetMessage().Message,
            result));
    }

    private IQueryable<UserPackage> ApplyFilter(IQueryable<UserPackage> query,
        GetAllServicePackagesPurchasedFilter filter,
        List<string> cursorValues, Guid userId)
    {
        // Always filter out deleted userPackages
        query = query.Where(x =>
            x.UserId == userId &&
            x.IsDeleted == false);

        // Filter Cursor
        var isAsc = filter.SortDirection == SortDirectionEnum.Asc;
        if (cursorValues.Count != 0)
        {
            var isParseSecondCursorValueSuccess = Guid.TryParse(cursorValues[1], out Guid idInCursor);
            if (isParseSecondCursorValueSuccess)
            {
                if (filter.SortBy.ToLower().Equals("price"))
                {
                    var isParseFirstCursorValueSuccess =
                        double.TryParse(cursorValues[0], out double priceInCursor);
                    if (isParseFirstCursorValueSuccess)
                    {
                        if (isAsc)
                        {
                            query = query.Where(x =>
                                x.ServicePackage.Price > priceInCursor ||
                                (x.ServicePackage.Price == priceInCursor && x.Id > idInCursor));
                        }
                        else
                        {
                            query = query.Where(x =>
                                x.ServicePackage.Price < priceInCursor ||
                                (x.ServicePackage.Price == priceInCursor && x.Id < idInCursor));
                        }
                    }
                }

                if (filter.SortBy.ToLower().Equals("priceAtPurchased"))
                {
                    var isParseFirstCursorValueSuccess =
                        double.TryParse(cursorValues[0], out double priceAtPurchasedInCursor);
                    if (isParseFirstCursorValueSuccess)
                    {
                        if (isAsc)
                        {
                            query = query.Where(x =>
                                x.PriceAtPurchased > priceAtPurchasedInCursor ||
                                (x.PriceAtPurchased == priceAtPurchasedInCursor && x.Id > idInCursor));
                        }
                        else
                        {
                            query = query.Where(x =>
                                x.PriceAtPurchased < priceAtPurchasedInCursor ||
                                (x.PriceAtPurchased == priceAtPurchasedInCursor && x.Id < idInCursor));
                        }
                    }
                }

                if (filter.SortBy.ToLower().Equals("purchasedDate"))
                {
                    var isParseFirstCursorValueSuccess =
                        DateTime.TryParse(cursorValues[0], out DateTime purchasedDateInCursor);
                    if (isParseFirstCursorValueSuccess)
                    {
                        if (isAsc)
                        {
                            query = query.Where(x =>
                                x.CreatedDate > purchasedDateInCursor ||
                                (x.CreatedDate == purchasedDateInCursor && x.Id > idInCursor));
                        }
                        else
                        {
                            query = query.Where(x =>
                                x.CreatedDate < purchasedDateInCursor ||
                                (x.CreatedDate == purchasedDateInCursor && x.Id < idInCursor));
                        }
                    }
                }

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

                if (filter.SortBy.ToLower().Equals("information"))
                {
                    if (isAsc)
                    {
                        query = query.Where(x =>
                            x.Information.CompareTo(cursorValues[0]) > 0 ||
                            (x.Information.Equals(cursorValues[0]) && x.Id > idInCursor));
                    }
                    else
                    {
                        query = query.Where(x =>
                            x.Information.CompareTo(cursorValues[0]) < 0 ||
                            (x.Information.Equals(cursorValues[0]) && x.Id > idInCursor));
                    }
                }
                else
                {
                    if (isAsc)
                    {
                        query = query.Where(x =>
                            x.ServicePackage.Name.CompareTo(cursorValues[0]) > 0 ||
                            (x.ServicePackage.Name.Equals(cursorValues[0]) && x.Id > idInCursor));
                    }
                    else
                    {
                        query = query.Where(x =>
                            x.ServicePackage.Name.CompareTo(cursorValues[0]) < 0 ||
                            (x.ServicePackage.Name.Equals(cursorValues[0]) && x.Id > idInCursor));
                    }
                }
            }
        }

        // Search by PackageTypeId
        if (filter.PackageTypeId != null)
        {
            query = query.Where(x =>
                x.ServicePackage.PackageTypeId == filter.PackageTypeId);
        }

        // Search by information or name or introduction
        if (!string.IsNullOrEmpty(filter.Search))
        {
            query = query.Where(x =>
                x.Information.ToLower().Contains(filter.Search.ToLower()) ||
                x.ServicePackage.Name.ToLower().Contains(filter.Search.ToLower()) ||
                x.ServicePackage.Description.ToLower().Contains(filter.Search.ToLower()));
        }

        return query;
    }

    private IQueryable<UserPackage> ApplySorting(IQueryable<UserPackage> query,
        GetAllServicePackagesPurchasedFilter filter)
    {
        var isAsc = filter.SortDirection == SortDirectionEnum.Asc;
        query = filter.SortBy switch
        {
            "price" => isAsc
                ? query.OrderBy(x => x.ServicePackage.Price).ThenByDescending(x => x.Id)
                : query.OrderByDescending(x => x.ServicePackage.Price).ThenByDescending(x => x.Id),
            "priceAtPurchased" => isAsc
                ? query.OrderBy(x => x.PriceAtPurchased).ThenByDescending(x => x.Id)
                : query.OrderByDescending(x => x.PriceAtPurchased).ThenByDescending(x => x.Id),
            "purchasedDate" => isAsc
                ? query.OrderBy(x => x.CreatedDate).ThenByDescending(x => x.Id)
                : query.OrderByDescending(x => x.CreatedDate).ThenByDescending(x => x.Id),
            "createdDate" => isAsc
                ? query.OrderBy(x => x.ServicePackage.CreatedDate).ThenByDescending(x => x.Id)
                : query.OrderByDescending(x => x.ServicePackage.CreatedDate).ThenByDescending(x => x.Id),
            "information" => isAsc
                ? query.OrderBy(x => x.Information).ThenByDescending(x => x.Id)
                : query.OrderByDescending(x => x.Information).ThenByDescending(x => x.Id),
            _ => isAsc
                ? query.OrderBy(x => x.ServicePackage.Name).ThenByDescending(x => x.Id)
                : query.OrderByDescending(x => x.ServicePackage.Name).ThenByDescending(x => x.Id),
        };
        return query;
    }

    private IEnumerable<ServicePackagePurchasedResponse> ApplyProjection(IEnumerable<UserPackage> servicePackages)
    {
        return servicePackages.Select(userPackage => new ServicePackagePurchasedResponse
        {
            Id = userPackage.Id.ToString(), Information = userPackage.Information,
            PriceAtPurchased = userPackage.PriceAtPurchased,
            PurchasedDate = userPackage.CreatedDate!.Value,
            ServicePackage = new ServicePackageDto()
            {
                Id = userPackage.ServicePackage.Id.ToString(), Name = userPackage.ServicePackage.Name,
                Price = userPackage.ServicePackage.Price, 
                CreatedDate = userPackage.ServicePackage.CreatedDate!.Value,
                Type = new PackageTypeDto()
                {
                    Id = userPackage.ServicePackage.PackageType.Id.ToString(),
                    Name = userPackage.ServicePackage.PackageType.Name,
                    CreatedDate = userPackage.ServicePackage.PackageType.CreatedDate!.Value,
                }
            }
        });
    }

    private string GetSortCursorValue(UserPackage userPackage, string sortBy)
    {
        var result = sortBy switch
        {
            "price" => userPackage.ServicePackage.Price.ToString(),
            "priceAtPurchased" => userPackage.PriceAtPurchased.ToString()!,
            "purchasedDate" => userPackage.CreatedDate.ToString()!,
            "createdDate" => userPackage.ServicePackage.CreatedDate.ToString()!,
            "information" => userPackage.Information!,
            _ => userPackage.ServicePackage.Name,
        };
        return result;
    }

    private static Result<Success<OffsetPagedResult<ServicePackagePurchasedResponse>>> FailureFromMessage(Error error)
    {
        return Result.Failure<Success<OffsetPagedResult<ServicePackagePurchasedResponse>>>(error);
    }
}