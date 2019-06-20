using System.Collections.Generic;

namespace Clinic.DB.Entitities
{
    public class User : BaseEntity
    {
        public User()
        {
            HealthCenters = new HashSet<HealthCenter>();
        }

        public string Email { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string PhoneNumber { get; set; }
        public string Picture { get; set; }
        public virtual Role Role { get; set; }
        public virtual ICollection<HealthCenter> HealthCenters { get; set; }
    }
}
