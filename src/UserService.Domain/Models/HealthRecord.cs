namespace UserService.Domain.Models;

/// <summary>
/// DomainEntity thể hiện từng chỉ số sức khỏe (đường huyết, huyết áp...) của bệnh nhân.
/// </summary>
public sealed class HealthRecord : DomainEntity<Guid>
{
    // ID hồ sơ bệnh nhân
    public Guid PatientId { get; private set; }

    // Loại chỉ số sức khỏe (đường huyết, huyết áp, v.v.)
    public RecordType RecordType { get; private set; }

    // Giá trị chỉ số (value object: có thể là SingleValue, BloodPressureValue...)
    public HealthRecordValue RecordValue { get; private set; }

    // Thời điểm đo (có thể cùng ngày, khác giờ)
    public DateTime MeasuredAt { get; private set; }

    // Ghi chú nhận xét của hệ thống
    public string? Note { get; private set; }

    private HealthRecord() { }

    private HealthRecord(Guid patientId,
        RecordType recordType,
        HealthRecordValue recordValue,
        DateTime measuredAt,
        string? note = null,
        Guid? id = null)
    {
        Id = id ?? Guid.NewGuid();
        PatientId = patientId;
        RecordType = recordType;
        RecordValue = recordValue ?? throw new ArgumentNullException(nameof(recordValue));
        MeasuredAt = measuredAt;
        Note = note?.Trim();
    }

    public static HealthRecord Create(Guid patientId, RecordType recordType, HealthRecordValue recordValue, DateTime measuredAt, string? note = null, Guid? id = null)
        => new(patientId, recordType, recordValue, measuredAt, note, id);

    public void UpdateRecord(HealthRecordValue newValue, DateTime measuredAt, string? note = null)
    {
        RecordValue = newValue ?? throw new ArgumentNullException(nameof(newValue));
        MeasuredAt = measuredAt;
        Note = note?.Trim();
    }
}
