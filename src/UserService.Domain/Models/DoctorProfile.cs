namespace UserService.Domain.Models;

public sealed class DoctorProfile : AggregateRoot<Guid>
{
    public Guid UserId { get; private set; }
    public int NumberOfExperiences { get; private set; }
    public DoctorPosition Position { get; private set; }
    public string Introduction { get; private set; } = null!;
    
    public Guid HospitalProfileId { get; private set; }
    public HospitalProfile HospitalProfile { get; private set; } = default!;
    
    private readonly List<Media> _medias = [];
    public IReadOnlyCollection<Media> Medias => _medias.AsReadOnly();
}