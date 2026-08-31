using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;

namespace Application.NotificationGroups.Queries.GetNotificationGroup
{
    public class NotificationGroupNotificationDto : NotificationBaseDto
    {
        public class Mapping : Profile
        {
            public Mapping()
            {
                CreateMap<Notification, NotificationGroupNotificationDto>();
            }
        }
    }
}
