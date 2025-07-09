namespace UserService.Domain.Models;

public sealed class HospitalStaff : AggregateRoot<Guid>
{
    public Guid UserId { get; private set; }
    
    public Guid HospitalProfileId { get; private set; }
    public HospitalProfile HospitalProfile { get; private set; } = default!;
}