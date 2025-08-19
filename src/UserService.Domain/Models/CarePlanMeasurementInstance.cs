﻿namespace UserService.Domain.Models;

public sealed class CarePlanMeasurementInstance : DomainEntity<Guid>
{
    // Ngày giờ dự kiến đo
    public DateTime ScheduledAt { get; private set; }

    // Trạng thái đo
    public bool IsCompleted { get; private set; }

    // Thời gian đã đo
    public DateTime? MeasuredAt { get; private set; }

    // PatientProfile
    public Guid PatientProfileId { get; private set; }
    public PatientProfile PatientProfile { get; private set; } = default!;

    // HealthRecord (nếu đã hoàn tất cập nhật)
    public Guid? HealthRecordId { get; private set; }
    public HealthRecord? HealthRecord { get; private set; }

    // Template gốc
    public Guid? CarePlanMeasurementTemplateId { get; private set; }
    public CarePlanMeasurementTemplate? CarePlanMeasurementTemplate { get; private set; }

    // Snapshot lại các trường quan trọng của Template gốc
    public RecordType RecordType { get; private set; }
    public HealthCarePlanPeriodType? Period { get; private set; }
    public HealthCarePlanSubTypeType? Subtype { get; private set; }
    public string? Reason { get; private set; }

    private CarePlanMeasurementInstance()
    {
    }

    public static CarePlanMeasurementInstance CreateFromTemplate(
        Guid id,
        Guid patientProfileId,
        CarePlanMeasurementTemplate template,
        DateTime scheduledAt)
    {
        return new CarePlanMeasurementInstance
        {
            Id = id,
            PatientProfileId = patientProfileId,
            CarePlanMeasurementTemplateId = template.Id,
            RecordType = template.RecordType,
            Period = template.Period,
            Subtype = template.Subtype,
            Reason = template.Reason,
            ScheduledAt = scheduledAt,
            IsCompleted = false,
            CreatedDate = DateTime.UtcNow,
            ModifiedDate = DateTime.UtcNow,
            IsDeleted = false
        };
    }
    
    public static CarePlanMeasurementInstance Create(
        Guid id,
        Guid patientProfileId,
        RecordType recordType,
        HealthCarePlanSubTypeType? subtype,
        DateTime scheduledAt)
    {
        return new CarePlanMeasurementInstance
        {
            Id = id,
            PatientProfileId = patientProfileId,
            RecordType = recordType,
            Subtype = subtype,
            ScheduledAt = scheduledAt,
            IsCompleted = false,
            CreatedDate = DateTime.UtcNow,
            ModifiedDate = DateTime.UtcNow,
            IsDeleted = false
        };
    }

    public void Update(
        RecordType recordType, HealthCarePlanSubTypeType? subtype,
        DateTime scheduledAt)
    {
        RecordType = recordType;
        Period = null;
        Subtype = subtype;
        ScheduledAt = scheduledAt;
        Reason = null;
        ModifiedDate = DateTime.UtcNow;
    }

    public void MarkCompleted(DateTime measuredAt, Guid healthRecordId)
    {
        IsCompleted = true;
        MeasuredAt = measuredAt;
        HealthRecordId = healthRecordId;
    }
}