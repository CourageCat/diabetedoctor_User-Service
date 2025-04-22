namespace UserService.Contract.Settings;

public class HospitalStaffSettings
{
    public const string SectionName = "HospitalStaffSettings";
    public string DefaultPassword { get; set; } = default!;
}
