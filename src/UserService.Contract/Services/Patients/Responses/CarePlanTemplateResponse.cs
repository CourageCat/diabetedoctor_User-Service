namespace UserService.Contract.Services.Patients.Responses;

public record CarePlanTemplateResponse
{
    public Guid Id { get; init; }
    public RecordEnum RecordType { get; init; }
    public HealthCarePlanPeriodEnum Period { get; init; }
    public HealthCarePlanSubTypeEnum?  SubType { get; init; }
    public string? Reason  { get; init; }
}