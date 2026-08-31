using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Models.MongoModels;
using Domain.Enums;

namespace Application.UserNotifications.Queries.GetAllUserNotifications
{
    public class GetAllUserNotificationsDto : UserNotificationBaseEntityDto
    {
        public class Mapping : Profile
        {
            public Mapping()
            {
                CreateMap<UserNotificationModel, GetAllUserNotificationsDto>()
                    .ForMember(dest => dest.ObjectType, opt => opt.MapFrom(src => (NotificationObjectTypes)src.ObjectType))
                    .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src._id));
            }
        }
    }
}
