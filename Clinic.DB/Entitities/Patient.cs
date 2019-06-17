using System;

namespace Clinic.DB.Entitities
{
    public class Patient : BaseEntity
    {
        public string Address { get; set; }
        public DateTime BirthDate { get; set; }
        public bool IsActive { get; set; }
        public string TAJNumber { get; set; }
        public virtual User User { get; set; }
    }
}
