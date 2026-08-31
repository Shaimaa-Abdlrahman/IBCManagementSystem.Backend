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
    public class GlossaryRepository : BaseRepository<Glossary>, IGlossaryRepository
    {
        public GlossaryRepository(AppDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<Glossary> GetGlossaryByKeyAsync(string key)
        {
            return await DbContext.Glossaries.FirstOrDefaultAsync(g => g.Key == key);
        }
    }
}
