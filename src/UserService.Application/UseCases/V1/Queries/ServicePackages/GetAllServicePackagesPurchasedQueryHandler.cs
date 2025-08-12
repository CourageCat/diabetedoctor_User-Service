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
        // Base query without Include — projecting directly into DTO
        var baseQuery = context.PaymentHistories
            .Where(x => x.UserId == query.UserId && !x.IsDeleted)
            .Select(ph => new ServicePackagePurchasedResponse
            {
                Id = ph.Id.ToString(),
                Information = ph.Information,
                PriceAtPurchased = ph.PriceAtPurchased,
                PurchasedDate = ph.CreatedDate!.Value,
                ServicePackage = new ServicePackageDto
                {
                    Id = ph.ServicePackage.Id.ToString(),
                    Name = ph.ServicePackage.Name,
                    Price = ph.ServicePackage.Price,
                    CreatedDate = ph.ServicePackage.CreatedDate!.Value,
                    Type = new PackageTypeDto
                    {
                        Id = ph.ServicePackage.PackageType.Id.ToString(),
                        Name = ph.ServicePackage.PackageType.Name,
                        CreatedDate = ph.ServicePackage.PackageType.CreatedDate!.Value
                    }
                }
            });

        // Decode cursor if any
        var cursorValues = new List<string>();
        if (query.Pagination.Cursor != null)
        {
            var decoded = Encoding.UTF8.GetString(Convert.FromBase64String(query.Pagination.Cursor));
            cursorValues.AddRange(decoded.Split('|').ToList());
        }

        // Apply filters (to the projection)
        baseQuery = ApplyFilter(baseQuery, query.Filters, cursorValues);

        // Apply sorting
        baseQuery = ApplySorting(baseQuery, query.Filters);

        // Pagination logic
        var list = await baseQuery
            .Take(query.Pagination.PageSize + 1)
            .ToListAsync(cancellationToken);

        var hasNext = list.Count > query.Pagination.PageSize;
        var nextCursor = "";
        if (hasNext)
        {
            list.RemoveRange(query.Pagination.PageSize, list.Count - query.Pagination.PageSize);
            var lastItem = list[^1];
            nextCursor = Convert.ToBase64String(
                Encoding.UTF8.GetBytes(
                    $"{GetSortCursorValue(lastItem, query.Filters.SortBy)}|{lastItem.Id}"
                )
            );
        }

        var result = CursorPagedResult<ServicePackagePurchasedResponse>.Create(
            list,
            query.Pagination.PageSize,
            nextCursor,
            hasNext
        );

        return Result.Success(new Success<CursorPagedResult<ServicePackagePurchasedResponse>>(
            ServicePackageMessages.GetAllServicePackagesPurchasedSuccessfully.GetMessage().Code,
            ServicePackageMessages.GetAllServicePackagesPurchasedSuccessfully.GetMessage().Message,
            result));
    }

    private IQueryable<ServicePackagePurchasedResponse> ApplyFilter(
        IQueryable<ServicePackagePurchasedResponse> query,
        GetAllServicePackagesPurchasedFilter filter,
        List<string> cursorValues)
    {
        var isAsc = filter.SortDirection == SortDirectionEnum.Asc;

        // Cursor pagination filter
        if (cursorValues.Count == 2 && Guid.TryParse(cursorValues[1], out var idInCursor))
        {
            var firstValue = cursorValues[0];

            if (filter.SortBy.Equals("price", StringComparison.OrdinalIgnoreCase) &&
                double.TryParse(firstValue, out var priceInCursor))
            {
                query = isAsc
                    ? query.Where(x => x.ServicePackage.Price > priceInCursor ||
                                       (x.ServicePackage.Price == priceInCursor && Guid.Parse(x.Id) > idInCursor))
                    : query.Where(x => x.ServicePackage.Price < priceInCursor ||
                                       (x.ServicePackage.Price == priceInCursor && Guid.Parse(x.Id) < idInCursor));
            }
            else if (filter.SortBy.Equals("priceAtPurchased", StringComparison.OrdinalIgnoreCase) &&
                     double.TryParse(firstValue, out var priceAtPurchasedInCursor))
            {
                query = isAsc
                    ? query.Where(x => x.PriceAtPurchased > priceAtPurchasedInCursor ||
                                       (x.PriceAtPurchased == priceAtPurchasedInCursor && Guid.Parse(x.Id) > idInCursor))
                    : query.Where(x => x.PriceAtPurchased < priceAtPurchasedInCursor ||
                                       (x.PriceAtPurchased == priceAtPurchasedInCursor && Guid.Parse(x.Id) < idInCursor));
            }
            else if (filter.SortBy.Equals("purchasedDate", StringComparison.OrdinalIgnoreCase) &&
                     DateTime.TryParse(firstValue, out var purchasedDateInCursor))
            {
                query = isAsc
                    ? query.Where(x => x.PurchasedDate > purchasedDateInCursor ||
                                       (x.PurchasedDate == purchasedDateInCursor && Guid.Parse(x.Id) > idInCursor))
                    : query.Where(x => x.PurchasedDate < purchasedDateInCursor ||
                                       (x.PurchasedDate == purchasedDateInCursor && Guid.Parse(x.Id) < idInCursor));
            }
            else if (filter.SortBy.Equals("createdDate", StringComparison.OrdinalIgnoreCase) &&
                     DateTime.TryParse(firstValue, out var createdDateInCursor))
            {
                query = isAsc
                    ? query.Where(x => x.ServicePackage.CreatedDate > createdDateInCursor ||
                                       (x.ServicePackage.CreatedDate == createdDateInCursor && Guid.Parse(x.Id) > idInCursor))
                    : query.Where(x => x.ServicePackage.CreatedDate < createdDateInCursor ||
                                       (x.ServicePackage.CreatedDate == createdDateInCursor && Guid.Parse(x.Id) < idInCursor));
            }
            else if (filter.SortBy.Equals("information", StringComparison.OrdinalIgnoreCase))
            {
                query = isAsc
                    ? query.Where(x => string.Compare(x.Information, firstValue, StringComparison.Ordinal) > 0 ||
                                       (x.Information == firstValue && Guid.Parse(x.Id) > idInCursor))
                    : query.Where(x => string.Compare(x.Information, firstValue, StringComparison.Ordinal) < 0 ||
                                       (x.Information == firstValue && Guid.Parse(x.Id) < idInCursor));
            }
            else
            {
                // Default sort by name
                query = isAsc
                    ? query.Where(x => string.Compare(x.ServicePackage.Name, firstValue, StringComparison.Ordinal) > 0 ||
                                       (x.ServicePackage.Name == firstValue && Guid.Parse(x.Id) > idInCursor))
                    : query.Where(x => string.Compare(x.ServicePackage.Name, firstValue, StringComparison.Ordinal) < 0 ||
                                       (x.ServicePackage.Name == firstValue && Guid.Parse(x.Id) < idInCursor));
            }
        }

        // Search by PackageTypeId
        if (filter.PackageTypeId != null)
        {
            query = query.Where(x => Guid.Parse(x.ServicePackage.Type.Id) == filter.PackageTypeId);
        }

        // Search keyword
        if (!string.IsNullOrEmpty(filter.Search))
        {
            var searchLower = filter.Search.ToLower();
            query = query.Where(x =>
                x.Information.ToLower().Contains(searchLower) ||
                x.ServicePackage.Name.ToLower().Contains(searchLower) ||
                x.ServicePackage.CreatedDate.ToString().ToLower().Contains(searchLower));
        }

        return query;
    }

    private IQueryable<ServicePackagePurchasedResponse> ApplySorting(
        IQueryable<ServicePackagePurchasedResponse> query,
        GetAllServicePackagesPurchasedFilter filter)
    {
        var isAsc = filter.SortDirection == SortDirectionEnum.Asc;
        return filter.SortBy switch
        {
            "price" => isAsc
                ? query.OrderBy(x => x.ServicePackage.Price).ThenByDescending(x => x.Id)
                : query.OrderByDescending(x => x.ServicePackage.Price).ThenByDescending(x => x.Id),
            "priceAtPurchased" => isAsc
                ? query.OrderBy(x => x.PriceAtPurchased).ThenByDescending(x => x.Id)
                : query.OrderByDescending(x => x.PriceAtPurchased).ThenByDescending(x => x.Id),
            "purchasedDate" => isAsc
                ? query.OrderBy(x => x.PurchasedDate).ThenByDescending(x => x.Id)
                : query.OrderByDescending(x => x.PurchasedDate).ThenByDescending(x => x.Id),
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
    }

    private string GetSortCursorValue(ServicePackagePurchasedResponse response, string sortBy)
    {
        return sortBy switch
        {
            "price" => response.ServicePackage.Price.ToString(),
            "priceAtPurchased" => response.PriceAtPurchased.ToString(),
            "purchasedDate" => response.PurchasedDate.ToString(),
            "createdDate" => response.ServicePackage.CreatedDate.ToString(),
            "information" => response.Information,
            _ => response.ServicePackage.Name
        };
    }
}
