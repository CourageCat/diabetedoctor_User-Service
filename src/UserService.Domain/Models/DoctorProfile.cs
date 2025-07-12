namespace UserService.Domain.Models;

public sealed class DoctorProfile : AggregateRoot<Guid>
{
    public Guid UserId { get; private set; }
    public int NumberOfExperiences { get; private set; }
    public DoctorPositionType Position { get; private set; }
    public string Introduction { get; private set; } = null!;
    
    public Guid HospitalProfileId { get; private set; }
    
    public Guid HospitalStaffId { get; private set; }
    public UserInfo User { get; private set; } = null!;
    public HospitalProfile HospitalProfile { get; private set; } = default!;
    public HospitalStaff HospitalStaff { get; private set; } = default!;
    
    private readonly List<Media> _medias = [];
    public IReadOnlyCollection<Media> Medias => _medias.AsReadOnly();

    private DoctorProfile()
    {
        
    }
    
    private DoctorProfile(
        Guid id,
        Guid userId,
        Guid hospitalProfileId,
        Guid hospitalStaffId,
        int numberOfExperiences,
        DoctorPositionType position,
        string introduction)
    {
        Id = id;
        UserId = userId;
        NumberOfExperiences = numberOfExperiences;
        Position = position;
        Introduction = introduction;
        HospitalProfileId = hospitalProfileId;
        HospitalStaffId = hospitalStaffId;
        CreatedDate = DateTime.UtcNow;
        ModifiedDate = DateTime.UtcNow;
        IsDeleted = false;
    }

    public static DoctorProfile Create
    (Guid id, 
        Guid userId,
        Guid hospitalProfileId,
        Guid hospitalStaffId,
        int numberOfExperiences,
        DoctorPositionType position,
        string introduction,
        IEnumerable<Media> medias)
    {
        var doctorProfile =  new DoctorProfile(id, userId, hospitalProfileId, hospitalStaffId, numberOfExperiences, position, introduction);
        doctorProfile._medias.AddRange(medias);
        return doctorProfile;
    }
    public static DoctorProfile CreateForSeedData
    (Guid id, 
        Guid userId,
        Guid hospitalProfileId,
        Guid hospitalStaffId,
        int numberOfExperiences,
        DoctorPositionType position,
        string introduction)
    {
        var doctorProfile = new DoctorProfile(id, userId, hospitalProfileId, hospitalStaffId, numberOfExperiences, position, introduction);
        return doctorProfile;
    }
}