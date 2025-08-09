using UserService.Contract.DTOs.ServicePackage;

namespace UserService.Contract.Services.ServicePackages.Commands;

public record CreateServicePackageCommand : ICommand<Success>
{
    public Guid UserId { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public double Price { get; init; }
    public Guid PackageTypeId { get; init; }
    public List<PackageFeatureRequestDto> PackageFeatures { get; init; } = [];
}