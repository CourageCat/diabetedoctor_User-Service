namespace UserService.Persistence.Configurations;

public class PatientConfiguration
    : IEntityTypeConfiguration<Domain.Models.Patient>
{
    public void Configure(EntityTypeBuilder<Patient> builder)
    {
        // Chỉ định Id là khóa chính
        builder.HasKey(o => o.Id);

        // OwnsOne
        builder.OwnsOne(
           pt => pt.Gender, identityBuilder =>
           {
               identityBuilder.Property(i => i.Value)
                   .IsRequired();
           });

        builder.OwnsOne(
           pt => pt.BloodType, identityBuilder =>
           {
               identityBuilder.Property(i => i.Value)
                   .IsRequired();
           });

        builder.OwnsOne(
            pt => pt.DiabetesType, identityBuilder =>
            {
                identityBuilder.Property(i => i.Value)
                    .IsRequired();
            });
    }
}
