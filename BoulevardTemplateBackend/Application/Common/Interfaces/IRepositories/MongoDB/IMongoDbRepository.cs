using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Models.MongoModels;
using MongoDB.Driver.Linq;

namespace Application.Common.Interfaces.IRepositories.MongoDB
{
    public interface IMongoDbRepository<T> where T : class
    {
        Task<T> AddAsync(T entity);
        Task<T> GetByIdAsync(string id);
        Task<bool> UpdateAsync(T entity, string id);
        Task<bool> DeleteAsync(string id);
        Task<bool> DeleteRangeAsync(List<string> ids);

        Task<IEnumerable<T>> GetAll();
        IQueryable<T> GetAllAsQueryable();
        Task AddRangeAsync(List<T> entities);

    }

}
