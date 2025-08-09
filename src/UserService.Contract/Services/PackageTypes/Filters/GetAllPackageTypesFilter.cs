namespace UserService.Contract.Services.PackageTypes.Filters;

public record GetAllPackageTypesFilter
{
    public string? Search { get; init; }
    public string SortBy { get; init; } = string.Empty;
    public SortDirectionEnum SortDirection { get; init; } = SortDirectionEnum.Asc;
}