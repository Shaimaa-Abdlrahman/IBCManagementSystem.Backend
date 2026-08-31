using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;

namespace Application.NotificationGroups.Queries.GetNotificationGroupsWithPagination
{
    public class GetNotificationGroupsWithPaginationDto : NotificationGroupsBaseDto
    {
        public class Mapping : Profile
        {
            public Mapping()
            {
                CreateMap<NotificationGroup, GetNotificationGroupsWithPaginationDto>();
            }
        }
    }
}
