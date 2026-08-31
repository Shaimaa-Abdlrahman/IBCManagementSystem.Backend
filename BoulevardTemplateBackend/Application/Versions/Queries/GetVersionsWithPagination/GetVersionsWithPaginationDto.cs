using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Models.MongoModels;

namespace Application.Versions.Queries.GetVersionsWithPagination
{
    public class GetVersionsWithPaginationDto : VersionBaseEntityDto
    {
        public class Mapping : Profile
        {
            public Mapping()
            {
                CreateMap<VersionModel, GetVersionsWithPaginationDto>()
                    .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src._id));
            }
        }
    }
}
