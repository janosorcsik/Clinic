using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Clinic.DB.Entitities.EntityConfigurations
{
    public class RoleConfiguration : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> builder)
        {
            builder.ToTable("Roles");
            builder.Property(r => r.Name).IsRequired().IsUnicode();
            builder.Property(r => r.CanViewPatient).IsRequired();
            builder.Property(r => r.CanEditPatient).IsRequired();
            builder.Property(r => r.CanDeletePatient).IsRequired();
            builder.Property(r => r.CanViewTherapist).IsRequired();
            builder.Property(r => r.CanEditTherapist).IsRequired();
            builder.Property(r => r.CanDeleteTherapist).IsRequired();
            builder.Property(r => r.CanEditClinicOpeningHours).IsRequired();
            builder.Property(r => r.CanEditClinicPicture).IsRequired();
            builder.Property(r => r.CanEditClinicText).IsRequired();
            builder.Property(r => r.CanEditAppointment).IsRequired();
            builder.Property(r => r.CanViewAnotherTherapistsAppointment).IsRequired();
            builder.Property(r => r.CanDeleteAppointment).IsRequired();
        }
    }
}
