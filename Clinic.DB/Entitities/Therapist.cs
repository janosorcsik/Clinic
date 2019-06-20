using System.Collections.Generic;

namespace Clinic.DB.Entitities
{
    public class Therapist : BaseEntity
    {
        public Therapist()
        {
            Patients = new HashSet<Patient>();
        }

        public string SealNumber { get; set; }
        public virtual User User { get; set; }
        public virtual ICollection<Patient> Patients { get; set; }
    }
}
