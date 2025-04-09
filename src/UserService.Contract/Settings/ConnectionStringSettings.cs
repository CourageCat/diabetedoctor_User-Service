namespace UserService.Contract.Settings;

public class ConnectionStringSettings
{
    public const string SectionName = "ConnectionStrings";
    public string DatabaseConnectionString { get; set; } = default!;
}
