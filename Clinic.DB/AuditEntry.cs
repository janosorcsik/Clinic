using System.Collections.Generic;
using Clinic.DB.Entitities;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Newtonsoft.Json;

namespace Clinic.DB
{
    public class AuditEntry
    {
        public EntityEntry Entry { get; set; }
        public long UserId { get; set; }
        public string Table { get; set; }
        public long Key { get; set; }
        public Dictionary<string, object> OldValues { get; } = new Dictionary<string, object>();
        public Dictionary<string, object> NewValues { get; } = new Dictionary<string, object>();
        public List<PropertyEntry> TemporaryProperties { get; } = new List<PropertyEntry>();

        public bool HasTemporaryProperties => TemporaryProperties.Count > 0;

        public Audit ToAudit() => new Audit
        {
            Table = Table,
            UserId = UserId,
            Key = Key,
            OldValues = OldValues.Count == 0 ? null : JsonConvert.SerializeObject(OldValues),
            NewValues = NewValues.Count == 0 ? null : JsonConvert.SerializeObject(NewValues)
        };
    }
}
