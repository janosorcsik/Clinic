using Clinic.Core.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Clinic.DB.Entitities.EntityConfigurations
{
    public class HealthCenterConfiguration : IEntityTypeConfiguration<HealthCenter>
    {
        public void Configure(EntityTypeBuilder<HealthCenter> builder)
        {
            builder.ToTable("HealthCenters");
            builder.Property(hc => hc.DataCardDefaultDescription).IsRequired().IsUnicode();
            builder.Property(hc => hc.HealthCenterName).IsRequired().IsUnicode().HasMaxLength(Length.HealthCenterName);
        }
    }
}
