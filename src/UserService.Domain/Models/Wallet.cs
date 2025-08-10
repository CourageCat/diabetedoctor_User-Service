namespace UserService.Domain.Models;

public class Wallet : AggregateRoot<Guid>
{
    public double? Revenue { get; private set; }
    public int? RemainingSessions { get; private set; }
    public Guid UserId { get; private set; }
    public UserInfo User { get; private set; } = null!;
}