using System.Text.Json;
using UserService.Domain.ValueObjects;

namespace UserService.Persistence.Configurations;

public class HealthRecordConfiguration
    : IEntityTypeConfiguration<HealthRecord>
{
    public void Configure(EntityTypeBuilder<HealthRecord> builder)
    {
        builder.HasKey(h => h.Id);

        builder.Property(h => h.RecordValue)
               .HasColumnType("jsonb")
               .HasConversion(
                v => JsonSerializer.Serialize(v, v.GetType(), new JsonSerializerOptions { WriteIndented = false }),
                v => JsonSerializer.Deserialize<HealthRecordValue>(v, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!
            );
    }
}
