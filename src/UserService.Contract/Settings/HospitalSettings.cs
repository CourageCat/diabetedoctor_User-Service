namespace UserService.Contract.Settings;

public class HospitalSettings
{
    public const string SectionName = "HospitalSettings";
    public string DefaultPassword { get; set; } = default!;
    public string DefaultAvatar { get; set; } = default!;
}