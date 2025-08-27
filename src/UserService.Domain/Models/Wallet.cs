namespace UserService.Domain.Models;

public class Wallet : AggregateRoot<Guid>
{
    public double Revenue { get; private set; }
    public Guid UserId { get; private set; }
    public UserInfo User { get; private set; } = null!;
    private readonly List<WalletTransaction> _walletTransactions = [];
    public IReadOnlyCollection<WalletTransaction> WalletTransactions => _walletTransactions.AsReadOnly();

    public Wallet()
    {
    }

    public Wallet(Guid id, double revenue, Guid userId)
    {
        Id = id;
        Revenue = revenue;
        UserId = userId;
        CreatedDate = DateTime.UtcNow;
        ModifiedDate = DateTime.UtcNow;
        IsDeleted = false;
    }

    public static Wallet Create(Guid walletId, double revenue, Guid userId)
    {
        return new Wallet(walletId, revenue, userId);
    }
    
    public void Update(double revenue)
    {
        Revenue += revenue;
    }
}