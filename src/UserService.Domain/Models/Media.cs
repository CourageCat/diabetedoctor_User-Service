namespace UserService.Domain.Models;

public class Media : DomainEntity<Guid>
{

    public string PublicId { get; private set; } = null!;
    public string PublicUrl { get; private set; } = null!;
    public Guid UploadedBy { get; private set; }
    public bool IsUsed { get; private set; }
    public DateTime? ExpiredAt { get; private set; }
    public MediaType Type { get; private set; }
    
    public Guid? HospitalProfileId { get; private set; }
    public HospitalProfile? HospitalProfile { get; private set; } = default!;
    
    public Guid? DoctorProfileId { get; private set; }
    public DoctorProfile? DoctorProfile { get; private set; } = default!;

    public static Media Create(Guid id, string publicId, string publicUrl, MediaType type, Guid uploadedBy)
    {
        return new Media
        {
            Id = id,
            PublicId = publicId,
            PublicUrl = publicUrl,
            Type = type,
            UploadedBy = uploadedBy,
            IsUsed = false,
            ExpiredAt = DateTime.UtcNow.AddHours(1),
            CreatedDate = DateTime.UtcNow,
            ModifiedDate = DateTime.UtcNow,
            IsDeleted = false
        };
    }

    public void Used()
    {
        IsUsed = true;
        ExpiredAt = null;
    }
}