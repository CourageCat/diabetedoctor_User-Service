namespace UserService.Domain.Models;

public sealed class HospitalStaff : AggregateRoot<Guid>
{
    public Guid UserId { get; private set; }
    public Guid HospitalProfileId { get; private set; }
    public Guid AdminProfileId { get; private set; }
    public UserInfo User { get; private set; } = null!;
    
    public HospitalProfile HospitalProfile { get; private set; } = default!;
    
    public AdminProfile AdminProfile { get; private set; } = default!;
    
    private readonly List<DoctorProfile> _doctorProfiles = [];
    public IReadOnlyCollection<DoctorProfile> DoctorProfiles => _doctorProfiles.AsReadOnly();
    
    private HospitalStaff(
        Guid id,
        Guid userId,
        Guid hospitalProfileId,
        Guid adminProfileId)
    {
        Id = id;
        UserId = userId;
        HospitalProfileId = hospitalProfileId;
        AdminProfileId = adminProfileId;
        CreatedDate = DateTime.UtcNow;
        ModifiedDate = DateTime.UtcNow;
        IsDeleted = false;
    }

    // Tạo thông tin
    public static HospitalStaff Create
    (Guid id, 
        Guid userId,
        Guid hospitalProfileId,
        Guid adminProfileId)
    {
        var hospitalStaff =  new HospitalStaff(id, userId, hospitalProfileId, adminProfileId);
        return hospitalStaff;
    }
}