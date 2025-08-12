using UserService.Contract.Services.ServicePackages.Commands;

namespace UserService.Domain.Models;

public class ServicePackage : AggregateRoot<Guid>
{
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public double Price { get; private set; }
    public bool IsActive { get; private set; }
    public Guid PackageTypeId { get; private set; }
    public Guid AdminProfileId { get; private set; }
    public PackageType PackageType { get; private set; } = null!;
    public AdminProfile AdminProfile { get; private set; } = null!;
    private readonly List<PaymentHistory> _paymentHistories = [];
    public IReadOnlyCollection<PaymentHistory> PaymentHistory => _paymentHistories.AsReadOnly();
    private readonly List<PackageFeature> _packageFeatures = [];
    public IReadOnlyCollection<PackageFeature> PackageFeatures => _packageFeatures.AsReadOnly();

    public ServicePackage()
    {
    }

    public ServicePackage(Guid id, string name, string description, double price, Guid packageTypeId, Guid adminProfileId)
    {
        Id = id;
        Name = name;
        Description = description;
        Price = price;
        PackageTypeId = packageTypeId;
        AdminProfileId = adminProfileId;
    }

    public static ServicePackage Create(Guid id, string name, string description, double price, Guid packageTypeId,
        Guid adminProfileId, List<PackageFeature> packageFeatures)
    {
        var servicePackage = new ServicePackage(id, name, description, price, packageTypeId, adminProfileId);
        servicePackage._packageFeatures.AddRange(packageFeatures);
        return servicePackage;
    }
}