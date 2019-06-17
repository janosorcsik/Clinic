using Clinic.Core.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Clinic.DB.Entitities.EntityConfigurations
{
    public class PatientConfiguration : IEntityTypeConfiguration<Patient>
    {
        public void Configure(EntityTypeBuilder<Patient> builder)
        {
            builder.ToTable("Patients");
            builder.Property(p => p.Address).IsRequired().IsUnicode();
            builder.Property(p => p.BirthDate).IsRequired().HasColumnType("date");
            builder.Property(p => p.IsActive).IsRequired();
            builder.Property(p => p.TAJNumber).IsRequired().IsUnicode().HasMaxLength(Length.TAJNumber).IsFixedLength(true);
        }
    }
}
