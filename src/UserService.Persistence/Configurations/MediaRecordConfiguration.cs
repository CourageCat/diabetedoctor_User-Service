namespace UserService.Persistence.Configurations;

public class MediaRecordConfiguration
    : IEntityTypeConfiguration<Domain.Models.MedicalRecord>
{
    public void Configure(EntityTypeBuilder<MedicalRecord> builder)
    {
        // Chỉ định Id là khóa chính
        builder.HasKey(o => o.Id);

        // OwnsOne
        builder.OwnsOne(
           mr => mr.DiabetesType, identityBuilder =>
           {
               identityBuilder.Property(i => i.Value)
                   .IsRequired();
           });
    }
}