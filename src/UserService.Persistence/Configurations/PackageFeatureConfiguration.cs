using System.Text.Json;
using UserService.Domain.ValueObjects;
using UserService.Persistence.DependencyInjection.Extensions;

namespace UserService.Persistence.Configurations;

public class PackageFeatureConfiguration
    : IEntityTypeConfiguration<PackageFeature>
{
    public void Configure(EntityTypeBuilder<PackageFeature> builder)
    {
        builder.HasKey(h => h.Id);

        builder.Property(h => h.Value)
            .HasColumnType("jsonb")
            .HasConversion(
                v => JsonSerializer.Serialize(v, v.GetType(), JsonSettings.Polymorphic),
                v => JsonSerializer.Deserialize<PackageFeatureValue>(v, JsonSettings.Polymorphic)!
            );
    }
}