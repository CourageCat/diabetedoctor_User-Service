using System.Text.Json;
using UserService.Domain.ValueObjects;
using UserService.Persistence.DependencyInjection.Extensions;

namespace UserService.Persistence.Configurations;

public class ServicePackageConfiguration
    : IEntityTypeConfiguration<ServicePackage>
{
    public void Configure(EntityTypeBuilder<ServicePackage> builder)
    {
        builder.HasKey(h => h.Id);

        builder
            .HasMany<PaymentHistory>("_paymentHistories") // use the field name, not the property
            .WithOne(ph => ph.ServicePackage)
            .HasForeignKey(ph => ph.ServicePackageId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}