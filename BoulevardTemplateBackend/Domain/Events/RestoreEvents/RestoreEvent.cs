using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Events.RestoreEvents
{
    public class RestoreEvent : BaseEvent
    {
        public string VersionId { get; set; } = null!;
        public UserActionEntityType EntityType { get; set; }
        public string ObjectId { get; set; } = null!;
    }
}
