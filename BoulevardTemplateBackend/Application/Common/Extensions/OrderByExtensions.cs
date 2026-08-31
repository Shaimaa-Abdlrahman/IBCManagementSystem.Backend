using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Utilities;

namespace Application.Common.Extensions
{
    /// <summary>
    /// these Extensions are used to sort Queryable of SQL and Mongo based on the properties of the type (object)
    /// we want to get it
    /// </summary>
    public static class OrderByExtensions
    {
        public static IQueryable<TSource> OrderBy<TSource>(
            this IQueryable<TSource> queryable,
            string sorts)
        {
            var sort = new SortCollection<TSource>(sorts);
            var x = sort.Apply(queryable);
            return x;
        }

        public static IQueryable<TSource> OrderBy<TSource>(
            this IQueryable<TSource> queryable,
            params string[] sorts)
        {
            var sort = new SortCollection<TSource>(sorts);
            return sort.Apply(queryable);
        }

        public static IQueryable<TSource> OrderBy<TSource>(
            this IQueryable<TSource> queryable,
            string sorts,
            out SortCollection<TSource> sortCollection)
        {
            sortCollection = new SortCollection<TSource>(sorts);
            return sortCollection.Apply(queryable);
        }
    }
}
