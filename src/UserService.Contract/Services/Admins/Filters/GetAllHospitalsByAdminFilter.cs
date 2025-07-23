namespace UserService.Contract.Services.Admins.Filters;

public record GetAllHospitalsByAdminFilter
{
    public string? Search { get; init; }
    public string SortBy { get; init; } = string.Empty;
    public SortDirectionEnum SortDirection { get; init; } = SortDirectionEnum.Asc;
}