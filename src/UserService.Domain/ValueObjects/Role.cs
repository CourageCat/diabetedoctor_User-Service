namespace UserService.Domain.ValueObjects;

public record Role
{
    public static Role None => new(RoleEnum.None);
    public static Role Patient => new(RoleEnum.Patient);
    public static Role Doctor => new(RoleEnum.Doctor);
    public static Role HospitalStaff => new(RoleEnum.HospitalStaff);
    public static Role SystemAdmin => new(RoleEnum.SystemAdmin);

    public RoleEnum Value { get; }

    private Role(RoleEnum value)
    {
        Value = value;
    }

    public bool CanAccessMedicalRecords() => Value == RoleEnum.Doctor || Value == RoleEnum.SystemAdmin;

    public static Role Of(RoleEnum role)
    {
        return new Role(role);
    }
}