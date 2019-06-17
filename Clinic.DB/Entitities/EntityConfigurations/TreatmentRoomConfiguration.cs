using Clinic.Core.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Clinic.DB.Entitities.EntityConfigurations
{
    public class TreatmentRoomConfiguration : IEntityTypeConfiguration<TreatmentRoom>
    {
        public void Configure(EntityTypeBuilder<TreatmentRoom> builder)
        {
            builder.ToTable("TreatmentRooms");
            builder.Property(tr => tr.Description).IsRequired().IsUnicode();
            builder.Property(tr => tr.RoomName).IsRequired().IsUnicode().HasMaxLength(Length.RoomName);
        }
    }
}
