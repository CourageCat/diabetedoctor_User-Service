namespace UserService.Domain.Models;

public class UserInfo : DomainEntity<Guid>
{
    public bool IsActive { get; private set; }

    private UserInfo() { }

    private UserInfo(bool isActive, Guid? id = null)
    {
        Id = id ?? Guid.NewGuid();
        IsActive = isActive;
    }

    public static UserInfo Create(bool isActive, Guid? id = null)
    {
        var userInfo = new UserInfo(isActive, id);
        return userInfo;
    }
}
