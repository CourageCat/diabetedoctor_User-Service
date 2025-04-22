namespace UserService.Domain.ValueObjects;

public record HospitalRole
{
    public static HospitalRole Admin => new(HospitalRoleEnum.Admin);
    public static HospitalRole Staff => new(HospitalRoleEnum.Staff);
    public static HospitalRole Nurse => new(HospitalRoleEnum.Nurse);
    public HospitalRoleEnum Value { get; }

    private HospitalRole(HospitalRoleEnum value)
    {
        Value = value;
    }
    public override string ToString() => Value.ToString();

    public static HospitalRole Of(HospitalRoleEnum hospitalRole)
    {
        return new HospitalRole(hospitalRole);
    }
}
