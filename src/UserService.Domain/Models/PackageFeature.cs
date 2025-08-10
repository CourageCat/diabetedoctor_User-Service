namespace UserService.Domain.Models;

public class PackageFeature : AggregateRoot<Guid>
{
    public PackageFeatureTypeType Type { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public PackageFeatureValue Value { get; private set; } = null!;
    public string Description { get; private set; } = string.Empty;
    public Guid AdminProfileId { get; private set; }
    public Guid ServicePackageId { get; private set; }
    public AdminProfile AdminProfile { get; private set; } = null!;
    public ServicePackage ServicePackage { get; private set; } = null!;

    public PackageFeature()
    {
        
    }

    public PackageFeature(PackageFeatureTypeType type, string name, PackageFeatureValue value, string description,
        Guid adminProfileId, Guid servicePackageId)
    {
        Type = type;
        Name = name;
        Value = value;
        Description = description;
        AdminProfileId = adminProfileId;
        ServicePackageId = servicePackageId;
    }

    public static PackageFeature Create(Guid id, PackageFeatureTypeType typeType, string name, PackageFeatureValue value,
        string description, Guid adminProfileId, Guid servicePackageId)
    {
        return new PackageFeature(typeType, name, value, description, adminProfileId, servicePackageId);
    }
}