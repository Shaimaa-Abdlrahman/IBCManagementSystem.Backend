using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;

namespace Application.OnboardingPages.Queries.GetOnboardingPagesWithPagination
{
    public class GetOnboardingPagesWithPaginationDto : OnboardingPageBaseDto
    {
        public class Mapping : Profile
        {
            public Mapping()
            {
                CreateMap<OnboardingPage, GetOnboardingPagesWithPaginationDto>();
            }
        }
    }
}
