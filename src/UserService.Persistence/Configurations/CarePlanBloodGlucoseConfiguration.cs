namespace UserService.Persistence.Configurations;

public class CarePlanBloodGlucoseConfiguration
    : IEntityTypeConfiguration<CarePlanMeasurementTemplate>
{
    public void Configure(EntityTypeBuilder<CarePlanMeasurementTemplate> builder)
    {
        builder.HasKey(h => h.Id);
        
        builder
            .HasMany(p => p.CarePlanMeasurementInstances)
            .WithOne(c => c.CarePlanMeasurementTemplate)
            .HasForeignKey(c => c.CarePlanMeasurementTemplateId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
