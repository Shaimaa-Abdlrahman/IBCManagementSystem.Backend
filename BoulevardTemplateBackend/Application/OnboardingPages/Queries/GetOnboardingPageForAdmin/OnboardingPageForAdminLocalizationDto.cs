using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;

namespace Application.OnboardingPages.Queries.GetOnboardingPageForAdmin
{
    public class OnboardingPageForAdminLocalizationDto : OnboardingPageLocalizationBaseDto
    {
        public class Mapping : Profile
        {
            public Mapping()
            {
                CreateMap<OnboardingPageLocalization, OnboardingPageForAdminLocalizationDto>();
            }
        }
    }
}
