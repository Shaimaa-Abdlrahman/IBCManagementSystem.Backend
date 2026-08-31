using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Models.Enums;
using Application.Common.Models.Identity;
using Application.Identity.Queries.GetUsersWithPagination;
using Domain.Enums;

namespace Application.Identity.Queries.GetProfile
{
    public class ProfileDto : UserBaseDto
    {
        public List<EntityBasePermissions> Permissions { get; set; } = new List<EntityBasePermissions>();
        public class Mapping : Profile
        {
            public Mapping()
            {
                CreateMap<IApplicationUser, ProfileDto>();
            }
        }
    }

}
