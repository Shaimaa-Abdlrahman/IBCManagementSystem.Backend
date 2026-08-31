using System.Linq.Expressions;
using Application.Common.Extensions;
using Application.Common.GenericExtensions;
using Application.Common.Models;

namespace Application.Common.Mappings
{
    public static class MappingExtensions
    {
        /// <summary>
        /// It seems to ToListAsync() method, but used to paginate the response by select specific number of elements (skip and take) based on number of the items in the response witch page wanted
        /// </summary>
        /// <typeparam name="TDestination">The type of the items (Dto normally)</typeparam>
        /// <param name="queryable">The queryable that pagination will apply on</param>
        /// <param name="pageNumber">The page number that wanted to be returned</param>
        /// <param name="pageSize">The number of items in the single page</param>
        /// <returns>PaginatedList of TDestination that has the items and another info like (TotalPages,TotalCount,HasPreviousPage,HasNextPage,.....etc)</returns>
        public static Task<PaginatedList<TDestination>> PaginatedListAsync<TDestination>(this IQueryable<TDestination> queryable, int pageNumber, int pageSize) where TDestination : class
            => PaginatedList<TDestination>.CreateAsync(queryable.AsNoTracking(), pageNumber, pageSize);

        //public static Task<List<TDestination>> ProjectToListAsync<TDestination>(this IQueryable queryable, IConfigurationProvider configuration) where TDestination : class
        //    => queryable.ProjectTo<TDestination>(configuration).AsNoTracking().ToListAsync();
        public static Task<List<TDestination2>> ProjectToListAsync<TDestination2, TDestination1>(this IQueryable<TDestination1> queryable, IConfigurationProvider configuration) where TDestination1 : class where TDestination2 : class
        {
            if (queryable.IsEntityFrameworkQueryable())
                return queryable.ProjectTo<TDestination2>(configuration).ToListAsync();
            else
                return Task.FromResult(queryable.ProjectTo<TDestination2>(configuration).ToList());
        }

        public static Task<bool> AnyAsyncApp<TSource>(this IQueryable<TSource> queryable, Expression<Func<TSource, bool>> predicate, CancellationToken cancellationToken) where TSource : class
        {
            if (queryable.IsEntityFrameworkQueryable())
                return Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.AnyAsync(queryable, predicate, cancellationToken);
            else
                return Task.FromResult(queryable.Any(predicate));
        }

        public static Task<bool> AllAsyncApp<TSource>(this IQueryable<TSource> queryable, Expression<Func<TSource, bool>> predicate, CancellationToken cancellationToken) where TSource : class
        {
            if (queryable.IsEntityFrameworkQueryable())
            {
                return Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.AllAsync(queryable, predicate, cancellationToken);
            }
            else
            {
                return Task.FromResult(queryable.All(predicate));
            }
        }


        public static IQueryable<TDestination> Order<TDestination>(this IQueryable<TDestination> queryable, string? sort) where TDestination : class
          => string.IsNullOrWhiteSpace(sort) ? queryable : queryable.OrderBy(sort);

    }
}
