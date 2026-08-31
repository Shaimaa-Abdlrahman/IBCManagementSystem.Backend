using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Models.MongoModels;

namespace Application.UserActions.Queries.GetUserAction
{
    public class GetMongoUserActionQueryDto : UserActionBaseDto
    {
        public class Mapping : Profile
        {
            public Mapping()
            {
                CreateMap<UserActionModel, GetMongoUserActionQueryDto>()
                    .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src._id));
            }
        }
    }
}
