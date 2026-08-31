using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Countries.Queries.GetCountriesWithPagination;
using Application.Utilities;
using Domain.Entities;

namespace Application.Languages.Queries.GetLanguagesWithPagination
{
    public class GetLanguagesWithPaginationDto : LanguageBaseDto
    {
        public class Mapping : Profile
        {
            public Mapping()
            {
                CreateMap<Language, GetLanguagesWithPaginationDto>();
            }
        }
    }

}
