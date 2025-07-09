namespace UserService.Domain.Models;

public sealed class HospitalProfile : AggregateRoot<Guid>
{
    public string Name { get; private set; } = null!;
    public string Email { get; private set; } = null!;
    public string PhoneNumber { get; private set; } = null!; 
    public string Website { get; private set; } = null!;
    public string Address { get; private set; } = null!;
    public string Introduction { get; private set; } = null!;
    public Image Thumbnail { get; private set; } = null!;
    
    private readonly List<Media> _medias = [];
    public IReadOnlyCollection<Media> Medias => _medias.AsReadOnly();
    
    private readonly List<DoctorProfile> _doctorProfiles = [];
    public IReadOnlyCollection<DoctorProfile> DoctorProfiles => _doctorProfiles.AsReadOnly();
    
    private readonly List<HospitalStaff> _hospitalStaffs = [];
    public IReadOnlyCollection<HospitalStaff> HospitalStaffs => _hospitalStaffs.AsReadOnly();
}