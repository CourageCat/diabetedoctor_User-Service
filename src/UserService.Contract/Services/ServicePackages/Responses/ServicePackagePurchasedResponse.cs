using UserService.Contract.DTOs.ServicePackage;

namespace UserService.Contract.Services.ServicePackages.Responses;

public record ServicePackagePurchasedResponse
{
    public string Id { get; init; } = string.Empty;
    public string Information { get; init; } = string.Empty;
    public double PriceAtPurchased { get; init; }
    public DateTime PurchasedDate { get; init; }
    public ServicePackageDto ServicePackage { get; init; } = null!;
}