using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Enums;

namespace Application.UserNotifications.Queries
{
    public class UserNotificationBaseEntityDto
    {
        public string Id { get; set; } = null!;
        public DateTimeOffset Created { get; set; }

        public string? CreatedBy { get; set; }

        public DateTimeOffset? LastModified { get; set; }

        public string? LastModifiedBy { get; set; }
        public string NotificationId { get; set; } = null!;
        public string UserId { get; set; } = null!;
        public string NotificationString { get; set; } = null!;
        public string NotificationName { get; set; } = null!;
        public string ObjectId { get; set; } = null!;
        public NotificationObjectTypes ObjectType { get; set; }
        public bool IsRead { get; set; } = false;
        public DateTimeOffset NotificationDate { get; set; }
    }
}
