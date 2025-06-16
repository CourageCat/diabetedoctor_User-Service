namespace UserService.Domain.Models;

public class HealthRecord : DomainEntity<Guid>
{
    public Guid RecordId { get; private set; }
    public Guid UserId { get; private set; }
    public RecordType RecordType { get; private set; } = default!;
    public HealthRecordValue RecordValue { get; private set; } = default!;
    public DateTime MeasuredAt { get; private set; }
    public string? Notes { get; private set; }

    public void UpdateRecord(HealthRecordValue newValue, DateTime measuredAt, string? notes = null)
    {
        RecordValue = newValue;
        MeasuredAt = measuredAt;
        Notes = notes;
    }
}
