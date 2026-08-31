using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Interfaces.IRepositories;
using Domain.Entities;
using Infrastructure.Data;

namespace Infrastructure.Repositories
{
    public class OnboardingPageLocalizationRepository : BaseRepository<OnboardingPageLocalization>, IOnboardingPageLocalizationRepository
    {
        public OnboardingPageLocalizationRepository(AppDbContext dbContext) : base(dbContext)
        {
        }

    }
}
