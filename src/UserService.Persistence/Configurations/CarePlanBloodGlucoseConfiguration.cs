namespace UserService.Persistence.Configurations;

public class CarePlanBloodGlucoseConfiguration
    : IEntityTypeConfiguration<CarePlanMeasurementTemplate>
{
    public void Configure(EntityTypeBuilder<CarePlanMeasurementTemplate> builder)
    {
        builder.HasKey(h => h.Id);
    }
}
