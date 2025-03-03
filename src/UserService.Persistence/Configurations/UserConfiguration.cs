using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace UserService.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<Domain.Models.User>
{
    public void Configure(EntityTypeBuilder<Domain.Models.User> builder)
    {
        builder.HasKey(o => o.Id);

        builder.OwnsOne(
       u => u.Avatar, identityBuilder =>
       {
           identityBuilder.Property(i => i.PublicUrl)
               .IsRequired();
       });
    }
}
