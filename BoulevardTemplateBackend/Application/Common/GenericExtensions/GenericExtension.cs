using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Query;
using MongoDB.Driver;
using MongoDB.Driver.Linq;

namespace Application.Common.GenericExtensions
{
    public static class GenericExtension // this extension dosn't work writ now
    {
        public static T ToNotNullable<T>(this T? item)
        {
            if (item != null)
            {
                return item is { } x ? x : item;
            }
            else
                return item;
        }

        //public static bool IsEntityFrameworkQueryable<T>(this IQueryable<T> queryable)
        //{
        //    var provider = queryable.Provider;
        //    return provider is IAsyncQueryProvider;
        //}
        //public static bool IsMongoQueryable<T>(this IQueryable<T> queryable)
        //{
        //    var provider = queryable.Provider;
        //    return provider is IMongoQueryProvider;
        //}
        public static bool IsEntityFrameworkQueryable<T>(this IQueryable<T> queryable)
        {
            return queryable.Provider is Microsoft.EntityFrameworkCore.Query.IAsyncQueryProvider;
        }

        public static bool IsMongoQueryable<T>(this IQueryable<T> queryable)
        {
            // فحص Provider لمكتبة MongoDB في الإصدار 3.x
            return queryable.Provider.GetType().FullName?.StartsWith("MongoDB.Driver") ?? false;
        }
    }
}
