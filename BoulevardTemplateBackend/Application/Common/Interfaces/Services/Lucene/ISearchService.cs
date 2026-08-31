using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Common.Interfaces.Services.Lucene
{
    public interface ISearchService<T> where T : class
    {
        void Index(T entity);
        void Delete(string id);
        List<T> Search(string query, int limit = 10);
        List<T> Search(IEnumerable<string> queries, int limit = 10);
    }
}
