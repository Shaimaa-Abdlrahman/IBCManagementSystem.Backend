using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Mongo
{
    public class UserNotificationMongo : MongoBaseAuditableEntity
    {
        public string NotificationId { get; set; } = null!;
        public string UserId { get; set; } = null!;
        public string NotificationString { get; set; } = null!;
        public string NotificationName { get; set; } = null!;
        public string ObjectId { get; set; } = null!;
        public int ObjectType { get; set; }
        public bool IsRead { get; set; } = false;
        public DateTimeOffset NotificationDate { get; set; }

    }
}
