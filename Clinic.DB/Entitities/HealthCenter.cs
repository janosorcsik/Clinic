using System.Collections.Generic;

namespace Clinic.DB.Entitities
{
    public class HealthCenter : BaseEntity
    {
        public HealthCenter()
        {
            TreatmentRooms = new HashSet<TreatmentRoom>();
        }

        public string DataCardDefaultDescription { get; set; }
        public string HealthCenterName { get; set; }
        public string Picture { get; set; }
        public virtual ICollection<TreatmentRoom> TreatmentRooms { get; set; }
    }
}
