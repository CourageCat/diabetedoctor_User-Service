namespace UserService.Domain.Models;

public class PackageType : AggregateRoot<Guid>
{
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public Guid AdminProfileId { get; private set; }
    public AdminProfile AdminProfile { get; private set; } = null!;
    private readonly List<ServicePackage> _servicePackages = [];
    public IReadOnlyCollection<ServicePackage> ServicePackages => _servicePackages.AsReadOnly();

    public PackageType()
    {
        
    }

    public PackageType(Guid id, string name, string description, Guid adminId)
    {
        Id = id;
        Name = name;
        Description = description;
        AdminProfileId = adminId;
    }
    public static PackageType Create(Guid id, string name, string description, Guid adminId)
    {
        return new PackageType(id, name, description, adminId);
    }
    public static PackageType CreateForSeedData(Guid id, string name, string description, Guid adminId)
    {
        return new PackageType(id, name, description, adminId);
    }
}