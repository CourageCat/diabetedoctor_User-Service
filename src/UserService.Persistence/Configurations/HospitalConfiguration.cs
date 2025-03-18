using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UserService.Domain.Models;

namespace UserService.Persistence.Configurations;

public class HospitalConfiguration
    : IEntityTypeConfiguration<Domain.Models.Hospital>
{
    public void Configure(EntityTypeBuilder<Hospital> builder)
    {
        // Chỉ định Id là khóa chính
        builder.HasKey(o => o.Id);

        // OwnsOne
        builder.OwnsOne(
           u => u.Logo, identityBuilder =>
           {
               identityBuilder.Property(i => i.PublicUrl)
                   .IsRequired();
           });
    }
}
