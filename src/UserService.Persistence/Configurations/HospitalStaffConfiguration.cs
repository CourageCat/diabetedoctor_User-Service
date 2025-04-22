namespace UserService.Persistence.Configurations;

public class HospitalStaffConfiguration
    : IEntityTypeConfiguration<Domain.Models.HospitalStaff>
{
    public void Configure(EntityTypeBuilder<HospitalStaff> builder)
    {
        // Chỉ định Id là khóa chính
        builder.HasKey(o => o.Id);

        // OwnsOne
        builder.OwnsOne(
           u => u.HospitalRole, identityBuilder =>
           {
               identityBuilder.Property(i => i.Value)
                   .IsRequired();
           });

        builder.OwnsOne(
        u => u.Gender, identityBuilder =>
        {
            identityBuilder.Property(i => i.Value)
                .IsRequired();
        });
    }
}
