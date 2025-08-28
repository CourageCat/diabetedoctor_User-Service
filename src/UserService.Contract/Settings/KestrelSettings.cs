namespace UserService.Contract.Settings;

public class KestrelSettings
{
    public const string SectionName = "KestrelSettings";
    public int HttpPort { get; init; }
}