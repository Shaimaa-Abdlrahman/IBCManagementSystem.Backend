using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Mappings;
using Application.Common.Models.Identity;

namespace Application.Identity.Queries.GetUsersWithPagination
{
    public class GetUsersWithPaginationDto : UserBaseDto
    {
        public bool IsActive { get; set; }
        public List<string> UserGroupsIds { get; set; } = new List<string>();
        public List<string> UserGroupsNames { get; set; } = new List<string>();

        public class Mapping : Profile
        {
            public Mapping()
            {
                CreateMap<IApplicationUser, GetUsersWithPaginationDto>();
            }
        }
    }
}
