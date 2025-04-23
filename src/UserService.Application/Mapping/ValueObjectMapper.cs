namespace UserService.Application.Mapping;

public static class ValueObjectMapper
{
    /// <summary>
    /// Map DTO sang ValueObject DiabetesType.
    /// </summary>
    public static Domain.ValueObjects.DiabetesType MapDiabetesType(DiabetesTypeDto dto)
    {
        var enumValue = DiabetesTypeMapper.ToDomain(dto);
        return Domain.ValueObjects.DiabetesType.Of(enumValue);
    }

    /// <summary>
    /// Map DTO sang ValueObject Gender.
    /// </summary>
    public static Domain.ValueObjects.Gender MapGender(GenderDto dto)
    {
        var enumValue = GenderTypeMapper.ToDomain(dto);
        return Domain.ValueObjects.Gender.Of(enumValue);
    }

    /// <summary>
    /// Map DTO sang ValueObject BloodType.
    /// </summary>
    public static Domain.ValueObjects.BloodType MapBloodType(BloodTypeDto dto)
    {
        var enumValue = BloodTypeMapper.ToDomain(dto);
        return Domain.ValueObjects.BloodType.Of(enumValue);
    }

    /// <summary>
    /// Map DTO sang ValueObject BloodType.
    /// </summary>
    public static Domain.ValueObjects.HospitalRole MapHospitalRoleType(HospitalRoleDto dto)
    {
        var enumValue = HospitalRoleMapper.ToDomain(dto);
        return Domain.ValueObjects.HospitalRole.Of(enumValue);
    }
}
