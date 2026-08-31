using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;

namespace Application.Languages.Queries.GetLanguageQuery
{
    public class GetLanguageDto : LanguageBaseDto
    {
        public class Mapping : Profile
        {
            public Mapping()
            {
                CreateMap<Language, GetLanguageDto>();
            }
        }
    }
}
