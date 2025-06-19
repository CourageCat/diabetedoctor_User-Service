namespace UserService.Contract.DTOs;

public sealed record SingleValueDto(string Type, double Value, string Unit, string? Note = null)
    : HealthRecordValueDto(Type);
