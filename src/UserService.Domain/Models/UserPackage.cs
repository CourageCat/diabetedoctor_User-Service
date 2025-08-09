namespace UserService.Domain.Models;

public class UserPackage : AggregateRoot<Guid>
{
    public string Information { get; private set; } = string.Empty;
    public double PriceAtPurchased { get; private set; }
    public Guid UserId { get; private set; }
    public Guid ServicePackageId { get; private set; }
    public UserInfo User { get; private set; } = null!;
    public ServicePackage ServicePackage { get; private set; } = null!;
}