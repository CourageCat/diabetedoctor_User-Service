namespace UserService.Contract.Settings;

public class HospitalSetting
{
    public const string SectionName = "HospitalSetting";
    public string DefaultPassword { get; set; } = default!;
}