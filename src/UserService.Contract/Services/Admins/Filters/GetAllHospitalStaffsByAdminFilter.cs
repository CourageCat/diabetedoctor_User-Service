namespace UserService.Contract.Services.Admins.Filters;

public record GetAllHospitalStaffsByAdminFilter
{
    public string? Search { get; init; }
    public GenderEnum? Gender { get; init; }
    public Guid? HospitalId { get; init; }
    public string SortBy { get; init; } = string.Empty;
    public SortDirectionEnum SortDirection { get; init; } = SortDirectionEnum.Asc;
}