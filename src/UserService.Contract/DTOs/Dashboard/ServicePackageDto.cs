namespace UserService.Contract.DTOs.Dashboard;

public record ServicePackageDto
{
    public string Id { get; init; } = null!;
    public string Name { get; init; }  = null!;
    public int NumberOfSelling { get; init; }
}