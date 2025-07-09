using UserService.Domain.Events;

namespace UserService.Domain.Models;

public class UserInfo : AggregateRoot<Guid>
{
    public string? Email { get; private set; }
    public string? PhoneNumber { get; private set; }
    public Image Avatar { get; private set; } = null!;
    public FullName FullName { get; private set; }
    public string DisplayName { get; private set; } = null!;
    public DateTime DateOfBirth { get; private set; }
    public GenderType Gender { get; private set; }
    public bool IsActive { get; private set; }

    private UserInfo() { }

    public UserInfo(string? email, string? phoneNumber, Image avatar, FullName fullName, DateTime dateOfBirth, GenderType gender, bool isActive, Guid? id = null)
    {
        Id = id ?? Guid.NewGuid();
        Email = email;
        PhoneNumber = phoneNumber;
        Avatar = avatar;
        FullName = fullName;
        DisplayName = fullName.ToString();
        DateOfBirth = dateOfBirth;
        Gender = gender;
        IsActive = isActive;
    }

    public static UserInfo Create(string? email, string? phoneNumber, Image avatar, FullName fullName, DateTime dateOfBirth, GenderType gender, Guid? id = null)
    {
        var userInfo = new UserInfo(email, phoneNumber, avatar, fullName, dateOfBirth, gender, true, id);
        var domainEvent = UserInfoCreatedDomainEvent.CreatePatient(userInfo);
        userInfo.AddDomainEvent(domainEvent);
        return userInfo;
    }
    
    // Cập nhật thông tin cơ bản
    public void UpdateBasicInfo(FullName? fullName, DateTime? dateOfBirth, GenderType? gender)
    {
        if (dateOfBirth is not null && dateOfBirth > DateTime.UtcNow)
            throw new ArgumentException("Ngày sinh không thể ở tương lai");
        
        if (fullName != null)
        {
            FullName = fullName;
            DisplayName = fullName.ToString();
        }
        DateOfBirth = dateOfBirth ?? DateOfBirth;
        Gender = gender ?? Gender;
    }
}
