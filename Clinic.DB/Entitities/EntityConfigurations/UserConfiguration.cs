using Clinic.Core.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Clinic.DB.Entitities.EntityConfigurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");
            builder.Property(u => u.Email).IsRequired().IsUnicode().HasMaxLength(Length.Email);
            builder.Property(u => u.UserName).IsRequired().IsUnicode().HasMaxLength(Length.UserName);
            builder.Property(u => u.Password).IsRequired().IsUnicode();
            builder.Property(u => u.PhoneNumber).IsRequired().IsUnicode().HasMaxLength(Length.PhoneNumber);
        }
    }
}
