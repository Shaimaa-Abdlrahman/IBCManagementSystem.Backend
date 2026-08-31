using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Domain.Entities;


namespace Application.Glossaries.Queries.GetGlossary
{
    public class GetGlossaryForAdminQueryDto : GlossaryBaseDto
    {
        [JsonPropertyName("localization")]
        public List<GetGlossaryLocalizationForAdminQueryDto> GlossaryLocalizationDtos { get; set; } = new List<GetGlossaryLocalizationForAdminQueryDto>();
        public class Mapping : Profile
        {
            public Mapping()
            {
                CreateMap<Glossary, GetGlossaryForAdminQueryDto>();

            }
        }
    }
}
