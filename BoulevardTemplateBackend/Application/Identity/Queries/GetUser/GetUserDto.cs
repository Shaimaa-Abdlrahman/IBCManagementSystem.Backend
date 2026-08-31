using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Models.Identity;
using Application.Identity.Queries.GetUsersWithPagination;

namespace Application.Identity.Queries.GetUser
{
    public class GetUserDto : UserBaseDto
    {
        public List<string>? NotificationGroupIds { get; set; } = new List<string>();
        public bool IsActive { get; set; }
        public List<string> GroupIds { get; set; } = new List<string>();

        public class Mapping : Profile
        {
            public Mapping()
            {
                CreateMap<IApplicationUser, GetUserDto>();
            }
        }

    }
}
