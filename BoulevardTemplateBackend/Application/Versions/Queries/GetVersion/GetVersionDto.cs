using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Models.MongoModels;
using Domain.Entities;

namespace Application.Versions.Queries.GetVersion
{
    public class GetVersionDto : VersionBaseEntityDto
    {
        public dynamic versioningDTOOld { get; set; } = null!;
        public dynamic versioningDTONew { get; set; } = null!;

        public List<VersionDetailModel> VersionDetails { get; set; } = new List<VersionDetailModel>();

        public class Mapping : Profile
        {
            public Mapping()
            {
                CreateMap<VersionModel, GetVersionDto>()
                    .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src._id));
            }
        }
    }
}
