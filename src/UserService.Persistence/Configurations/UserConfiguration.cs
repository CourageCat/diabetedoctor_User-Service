namespace UserService.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<Domain.Models.User>
{
    public void Configure(EntityTypeBuilder<Domain.Models.User> builder)
    {
        // Chỉ định Id là khóa chính
        builder.HasKey(o => o.Id);

        // OwnsOne
        builder.OwnsOne(
            u => u.Role, identityBuilder =>
            {
                identityBuilder.Property(i => i.Value)
                    .IsRequired();
            });

        builder.OwnsOne(
           u => u.Avatar, identityBuilder =>
           {
               identityBuilder.Property(i => i.PublicUrl)
                   .IsRequired();
           });

        // Thiết lập mối quan hệ 1 - 1 với Hospital Staff
        builder
            .HasOne(u => u.HospitalStaff)
            .WithOne(d => d.User)
            .HasForeignKey<HospitalStaff>(d => d.UserId);

        // Thiết lập mối quan hệ 1-1 với Doctor
        builder
            .HasOne(u => u.Doctor)
            .WithOne(d => d.User)
            .HasForeignKey<Doctor>(d => d.UserId);

        // Thiết lập mối quan hệ 1-1 với Patient
        builder
            .HasOne(u => u.Patient)
            .WithOne(p => p.User)
            .HasForeignKey<Patient>(p => p.UserId);
    }
}