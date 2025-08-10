using UserService.Contract.DTOs.ServicePackage;

namespace UserService.Contract.Services.ServicePackages.Responses;

public record ServicePackageResponse
{
    public string Id { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string? Description { get; init; } = null!;
    public double Price { get; init; }
    public bool? IsActive { get; init; }
    public DateTime CreatedDate { get; init; }
    public PackageTypeDto Type { get; init; } = null!;
    public List<PackageFeatureDto>? Features { get; init; } = null!;
}