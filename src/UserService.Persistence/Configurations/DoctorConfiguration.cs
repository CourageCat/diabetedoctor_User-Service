namespace UserService.Persistence.Configurations;

public class DoctorConfiguration
    : IEntityTypeConfiguration<Domain.Models.Doctor>
{
    public void Configure(EntityTypeBuilder<Doctor> builder)
    {
        // Chỉ định Id là khóa chính
        builder.HasKey(o => o.Id);
    }
}

