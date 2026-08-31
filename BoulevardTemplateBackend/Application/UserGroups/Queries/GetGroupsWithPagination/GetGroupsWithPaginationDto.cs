using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Models.Identity;

namespace Application.UserGroups.Queries.GetGroupsWithPagination
{
    public class GetGroupsWithPaginationDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public class Mapping : Profile
        {
            public Mapping()
            {
                CreateMap<IApplicationGroup, GetGroupsWithPaginationDto>();
            }
        }
    }
}
