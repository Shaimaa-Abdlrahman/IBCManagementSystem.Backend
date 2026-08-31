using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Interfaces.IRepositories;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class GlossaryLocalizationRepository : BaseRepository<GlossaryLocalization>, IGlossaryLocalizationRepository
    {
        public GlossaryLocalizationRepository(AppDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<List<GlossaryLocalization>> GetAllByLanguageIdAsync(Guid languageId)
        {
            return await DbContext.GlossariesLocalization
                .Where(gl => gl.LanguageId == languageId)
                .ToListAsync();
        }

        public async Task<List<GlossaryLocalization>> GetGlossaryLocalizationByGlossaryIdAsync(Guid glossaryId)
        {
            return await DbContext.GlossariesLocalization
                .Where(gl => gl.GlossaryId == glossaryId)
                .ToListAsync();
        }
    }
}
