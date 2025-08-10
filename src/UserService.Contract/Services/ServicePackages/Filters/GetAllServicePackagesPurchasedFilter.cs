using Microsoft.AspNetCore.Mvc;

namespace UserService.Contract.Services.ServicePackages.Filters;

public class GetAllServicePackagesPurchasedFilter
{
    public string? Search { get; init; }
    [FromQuery(Name = "Features")]
    public PackageFeatureTypeEnum[]? Features { get; set; } = default!;
    public Guid? PackageTypeId { get; init; }
    public string SortBy { get; init; } = string.Empty;
    public SortDirectionEnum SortDirection { get; init; } = SortDirectionEnum.Asc;
}