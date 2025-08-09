namespace UserService.Contract.Services.PackageTypes.Responses;

public record PackageTypeResponse
{
  public string Id { get; init; } = string.Empty;
  public string Name { get; init; } = string.Empty;
  public string? Description { get; init; } = string.Empty;
  public DateTime CreatedDate { get; init; }
}