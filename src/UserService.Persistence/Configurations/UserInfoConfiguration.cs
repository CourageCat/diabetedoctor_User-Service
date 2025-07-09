using System.Text.Json;

namespace UserService.Persistence.Configurations;

public class UserInfoConfiguration
    : IEntityTypeConfiguration<UserInfo>
{
    public void Configure(EntityTypeBuilder<UserInfo> builder)
    {
        builder.HasKey(p => p.Id);
        
        builder.OwnsOne(
           p => p.Avatar, condition =>
           {
               condition.Property(c => c.PublicId);

               condition.Property(c => c.Url)
                   .IsRequired();
           });

        builder.OwnsOne(
            p => p.FullName, condition =>
            {
                condition.Property(c => c.FirstName)
                    .IsRequired();

                condition.Property(c => c.MiddleName);

                condition.Property(c => c.LastName)
                    .IsRequired();
            });
    }
}
