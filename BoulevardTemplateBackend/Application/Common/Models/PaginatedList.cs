using Application.Common.GenericExtensions;
using MongoDB.Driver;
using MongoDB.Driver.Linq;

namespace Application.Common.Models
{
    public class PaginatedList<T>
    {
        public IReadOnlyCollection<T> Items { get; }
        public int PageNumber { get; }
        public int PageSize { get; set; }
        public int TotalPages { get; }
        public int TotalCount { get; }

        public PaginatedList(IReadOnlyCollection<T> items, int count, int pageNumber, int pageSize)
        {
            PageNumber = pageNumber;
            PageSize = pageSize;
            TotalPages = (int)Math.Ceiling(count / (double)pageSize);
            TotalCount = count;
            Items = items;
        }

        public bool HasPreviousPage => PageNumber > 1;

        public bool HasNextPage => PageNumber < TotalPages;

        public static async Task<PaginatedList<T>> CreateAsync(IQueryable<T> source, int pageNumber, int pageSize, Guid? specificId = null)
        {
            try
            {
                int count;
                List<T> items;

                // 1. التعامل مع استعلامات Entity Framework Core
                if (source.IsEntityFrameworkQueryable())
                {
                    count = await EntityFrameworkQueryableExtensions.CountAsync(source);

                    var query = pageSize != -1
                        ? source.Skip((pageNumber - 1) * pageSize).Take(pageSize)
                        : source;

                    items = await EntityFrameworkQueryableExtensions.ToListAsync(query);
                }
                // 2. التعامل مع استعلامات MongoDB (الإصدار 3.x)
                else if (source.IsMongoQueryable())
                {
                    count = await MongoQueryable.CountAsync(source);

                    var query = pageSize != -1
                        ? source.Skip((pageNumber - 1) * pageSize).Take(pageSize)
                        : source;

                    items = await MongoQueryable.ToListAsync(query);
                }
                // 3. التعامل مع In-Memory IQueryable القياسية
                else
                {
                    count = source.Count();

                    var query = pageSize != -1
                        ? source.Skip((pageNumber - 1) * pageSize).Take(pageSize)
                        : source;

                    items = query.ToList();
                }

                if (pageSize == -1)
                    pageSize = count;

                return new PaginatedList<T>(items, count, pageNumber, pageSize);
            }
            catch (Exception)
            {
                throw; // الحفاظ على Stack Trace الأصلي للاستثناء
            }
        }
    }
}
