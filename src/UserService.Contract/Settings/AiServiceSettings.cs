namespace UserService.Contract.Settings;

public class AiServiceSettings
{
    public const string SectionName = "AiServiceSettings";
    public string Url { get; set; } = null!;
}