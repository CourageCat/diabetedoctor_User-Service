namespace UserService.Domain.Models;

public sealed class AdminProfile : AggregateRoot<Guid>
{
    public Guid UserId { get; private set; }
    public UserInfo User { get; private set; } = null!;

    private readonly List<HospitalStaff> _hospitalStaffs = [];
    public IReadOnlyCollection<HospitalStaff> HospitalStaffs => _hospitalStaffs.AsReadOnly();

    private AdminProfile(
        Guid id,
        Guid userId)
    {
        Id = id;
        UserId = userId;
        CreatedDate = DateTime.UtcNow;
        ModifiedDate = DateTime.UtcNow;
        IsDeleted = false;
    }

    // Tạo thông tin
    public static AdminProfile Create
    (Guid id,
        Guid userId)
    {
        var adminProfile = new AdminProfile(id, userId);
        return adminProfile;
    }
}