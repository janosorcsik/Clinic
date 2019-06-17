using System;

namespace Clinic.DB.Entitities
{
    public class Audit : BaseEntity
    {
        public string Table { get; set; }
        public DateTime DateTime { get; set; }
        public long Key { get; set; }
        public string OldValues { get; set; }
        public string NewValues { get; set; }
        public virtual User User { get; set; }
    }
}
