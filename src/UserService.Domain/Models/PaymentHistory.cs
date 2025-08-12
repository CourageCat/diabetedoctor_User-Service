namespace UserService.Domain.Models;

public class PaymentHistory : AggregateRoot<Guid>
{
    public string Information { get; private set; } = null!;
    public double PriceAtPurchased { get; private set; }
    public long OrderId { get; private set; }
    public Guid UserId { get; private set; }
    public Guid ServicePackageId { get; private set; }
    public UserInfo User { get; private set; } = null!;
    public ServicePackage ServicePackage { get; private set; } = null!;

    public PaymentHistory(string information, double priceAtPurchased, Guid userId, Guid servicePackageId, long orderId)
    {
        Information = information;
        PriceAtPurchased = priceAtPurchased;
        UserId = userId;
        ServicePackageId = servicePackageId;
        OrderId = orderId;
    }

    public static PaymentHistory Create(string information, double priceAtPurchased, Guid userId, Guid servicePackageId, long orderId)
    {
        return new PaymentHistory(information, priceAtPurchased, userId, servicePackageId, orderId);
    }
}