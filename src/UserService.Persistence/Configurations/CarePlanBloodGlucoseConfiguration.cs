using UserService.Domain.ValueObjects;
using UserService.Persistence.DependencyInjection.Extensions;

namespace UserService.Persistence.Configurations;

public class CarePlanBloodGlucoseConfiguration
    : IEntityTypeConfiguration<CarePlanBloodGlucose>
{
    public void Configure(EntityTypeBuilder<CarePlanBloodGlucose> builder)
    {
        builder.HasKey(h => h.Id);

        builder.OwnsOne(
             c => c.Schedule, condition =>
             {
                 condition.Property(c => c.MorningBefore)
                     .IsRequired();

                 condition.Property(c => c.MorningAfter)
                     .IsRequired();

                 condition.Property(c => c.NoonBefore)
                     .IsRequired();

                 condition.Property(c => c.NoonAfter)
                     .IsRequired();

                 condition.Property(c => c.AfternoonBefore)
                     .IsRequired();

                 condition.Property(c => c.AfternoonAfter)
                     .IsRequired();

                 condition.Property(c => c.BeforeSleep)
                     .IsRequired();
             });
    }
}
