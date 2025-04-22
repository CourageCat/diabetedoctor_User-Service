namespace UserService.Application.Mapping;

public static class HospitalRoleMapper
{
    public static HospitalRoleDto ToDto(HospitalRoleEnum hospitalRoleEnum)
    {
        return hospitalRoleEnum switch
        {
            HospitalRoleEnum.Admin => HospitalRoleDto.Admin,
            HospitalRoleEnum.Staff => HospitalRoleDto.Staff,
            HospitalRoleEnum.Nurse => HospitalRoleDto.Nurse,
            _ => throw new ArgumentOutOfRangeException(nameof(hospitalRoleEnum), hospitalRoleEnum, null)
        };
    }

    public static HospitalRoleEnum ToDomain(HospitalRoleDto hospitalRoleDto)
    {
        return hospitalRoleDto switch
        {
            HospitalRoleDto.Admin => HospitalRoleEnum.Admin,
            HospitalRoleDto.Staff => HospitalRoleEnum.Staff,
            HospitalRoleDto.Nurse => HospitalRoleEnum.Nurse,
            _ => throw new ArgumentOutOfRangeException(nameof(hospitalRoleDto), hospitalRoleDto, null)
        };
    }
}