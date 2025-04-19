namespace UserService.Contract.DTOs;

public record MedicalRecordDto(
    DiabetesTypeDto DiabetesType,
    string Treatment,
    string MedicalHistory,
    string Condition,
    Guid? Id = null
);