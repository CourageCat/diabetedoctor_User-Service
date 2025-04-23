namespace UserService.Persistence.Configurations;

public class DoctorConfiguration
    : IEntityTypeConfiguration<Domain.Models.Doctor>
{
    public void Configure(EntityTypeBuilder<Doctor> builder)
    {
        // Chỉ định Id là khóa chính
        builder.HasKey(o => o.Id);

        // OwnsOne
        builder.OwnsOne(
           u => u.Gender, identityBuilder =>
           {
               identityBuilder.Property(i => i.Value)
                   .IsRequired();
           });
    }
}

