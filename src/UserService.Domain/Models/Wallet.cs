namespace UserService.Domain.Models;

public class Wallet : AggregateRoot<Guid>
{
    public double? Revenue { get; private set; }
    public int? RemainingSessions { get; private set; }
    public Guid UserId { get; private set; }
    public UserInfo User { get; private set; } = null!;

    public Wallet()
    {
    }

    public Wallet(double? revenue, int? remainingSessions, Guid userId)
    {
        Revenue = revenue;
        RemainingSessions = remainingSessions;
        UserId = userId;
    }

    public static Wallet Create(double? revenue, int? remainingSessions, Guid userId)
    {
        return new Wallet(revenue, remainingSessions, userId);
    }

    public void Update(double? revenue, int? remainingSessions)
    {
        if (revenue is not null)
            Revenue = revenue;
        if (remainingSessions is not null)
            RemainingSessions = remainingSessions;
    }
    
    public void UseConsultation()
    {
        RemainingSessions--;
    }
}