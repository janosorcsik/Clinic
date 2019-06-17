using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Clinic.DB.Entitities.EntityConfigurations
{
    public class AuditConfiguration : IEntityTypeConfiguration<Audit>
    {
        public void Configure(EntityTypeBuilder<Audit> builder)
        {
            builder.ToTable("Audits");
            builder.Property(a => a.Table).IsRequired().IsUnicode();
            builder.Property(a => a.DateTime).IsRequired().HasDefaultValue(DateTime.UtcNow);
            builder.Property(a => a.Key).IsRequired();
            builder.Property(a => a.OldValues).IsUnicode();
            builder.Property(a => a.NewValues).IsRequired().IsUnicode();
            builder.Property(a => a.UserId).IsRequired().IsUnicode();
        }
    }
}
