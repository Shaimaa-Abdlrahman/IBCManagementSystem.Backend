using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;

namespace Application.Glossaries.Queries.GetGlossary
{
    public class GetGlossaryLocalizationForAdminQueryDto : GlossaryLocalizationBaseDto
    {
        public class Mapping : Profile
        {
            public Mapping()
            {
                CreateMap<GlossaryLocalization, GetGlossaryLocalizationForAdminQueryDto>();
            }
        }
    }
}
