namespace UserService.Contract.Services.PackageTypes.Commands;

public record CreatePackageTypeCommand : ICommand<Success>
{
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public Guid AdminId { get; init; }
}