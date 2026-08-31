using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Models.MongoModels;

namespace Application.UserActions.Queries.GetUserActionsWithPagination
{
    public class GetUserActionsWithPaginationDto : UserActionBaseDto
    {
        public class Mapping : Profile
        {
            public Mapping()
            {
                CreateMap<UserActionModel, GetUserActionsWithPaginationDto>()
                    .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src._id));
            }
        }
    }
}
