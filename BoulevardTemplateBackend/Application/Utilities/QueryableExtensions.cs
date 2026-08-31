using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Models;

namespace Application.Utilities
{
    public static class QueryableExtensions
    {
        public static IQueryable<T> ApplyFilters<T>(this IQueryable<T> source, List<FilterCriteria> filters)

        {

            var parameter = Expression.Parameter(typeof(T), "x");

            Expression expression = null;

            foreach (var filter in filters)

            {

                var member = Expression.Property(parameter, filter.FieldName);

                var memberType = Nullable.GetUnderlyingType(member.Type) ?? member.Type;

                object convertedValue;
                object convertedValueTow;

                // معالجة القوائم

                bool isList = memberType.IsGenericType &&

                              (memberType.GetGenericTypeDefinition() == typeof(List<>)

                               || memberType.GetInterfaces().Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IEnumerable<>)));

                if (isList)

                {

                    // يجب معرفة نوع العناصر داخل القائمة

                    var elementType = memberType.GetGenericArguments()[0];
                    if (elementType == typeof(Guid))
                    {
                        convertedValue = Guid.Parse(filter.Value.ToString());
                    }
                    else if (elementType == typeof(Guid?))
                    {
                        convertedValue = string.IsNullOrEmpty(filter.Value?.ToString())
                            ? null
                            : Guid.Parse(filter.Value.ToString());
                    }
                    else
                        convertedValue = Convert.ChangeType(filter.Value, elementType);

                }

                else if (memberType.IsEnum)

                {

                    // Convert filter value to Enum type

                    convertedValue = Enum.Parse(memberType, filter.Value);

                }
                else if (memberType == typeof(Guid))
                {
                    var firstValue = filter.Value.Split(',')[0];
                    convertedValue = Guid.Parse(firstValue.ToString());
                }
                else if (memberType != typeof(DateTime) && memberType != typeof(DateTime?))
                {
                    convertedValue = Convert.ChangeType(filter.Value, memberType);
                }
                else
                {
                    var firstValue = filter.Value.Split(',')[0];
                    //var secondValue = filter.Value.Split(',')[1];
                    convertedValue = Convert.ChangeType(firstValue, memberType);
                    //convertedValueTow = Convert.ChangeType(secondValue, memberType);
                }

                Expression constant;

                if (isList)

                {

                    // نوع القيمة الممررة يجب أن يكون elementType وليس نوع القائمة نفسها

                    var elementType = memberType.GetGenericArguments()[0];

                    constant = Expression.Constant(convertedValue, elementType);

                }

                else

                {

                    constant = Expression.Constant(convertedValue, member.Type);

                }

                Expression comparison = null;

                switch (filter.Operation.ToLower())

                {

                    case "equals":

                        comparison = Expression.Equal(member, constant);

                        break;

                    case "notequals":

                        comparison = Expression.NotEqual(member, constant);

                        break;

                    case "gt":

                        comparison = Expression.GreaterThan(member, constant);

                        break;

                    case "gte":

                        comparison = Expression.GreaterThanOrEqual(member, constant);

                        break;

                    case "lt":

                        comparison = Expression.LessThan(member, constant);

                        break;

                    case "lte":

                        comparison = Expression.LessThanOrEqual(member, constant);

                        break;

                    case "contains":

                        if (isList)

                        {

                            // ندعو دالة Contains للقائمة

                            var containsMethod = memberType.GetMethod("Contains", new[] { constant.Type });

                            comparison = Expression.Call(member, containsMethod, constant);

                        }

                        else if (member.Type == typeof(string))

                        {

                            comparison = Expression.Call(member, typeof(string).GetMethod("Contains", new[] { typeof(string) }), constant);

                        }

                        break;

                    case "notcontains":

                        if (member.Type == typeof(string))

                        {

                            var containsMethod = typeof(string).GetMethod("Contains", new[] { typeof(string) });

                            var containsCall = Expression.Call(member, containsMethod, constant);

                            comparison = Expression.Not(containsCall);

                        }

                        break;

                    case "startswith":

                        if (member.Type == typeof(string))

                        {

                            comparison = Expression.Call(member, typeof(string).GetMethod("StartsWith", new[] { typeof(string) }), constant);

                        }

                        break;

                    case "endswith":

                        if (member.Type == typeof(string))

                        {

                            comparison = Expression.Call(member, typeof(string).GetMethod("EndsWith", new[] { typeof(string) }), constant);

                        }

                        break;

                    case "isempty":

                        comparison = Expression.Equal(member, Expression.Constant(string.Empty));

                        break;

                    case "isnotempty":

                        comparison = Expression.NotEqual(member, Expression.Constant(string.Empty));

                        break;

                    case "isnull":

                        comparison = Expression.Equal(member, Expression.Constant(null, member.Type));

                        break;

                    case "isnotnull":

                        comparison = Expression.NotEqual(member, Expression.Constant(null, member.Type));

                        break;

                    case "datebefore":

                        if (member.Type == typeof(DateTime) || member.Type == typeof(DateTime?))

                        {

                            comparison = Expression.LessThan(member, constant);

                        }

                        break;

                    case "dateis":

                        if (member.Type == typeof(DateTime) || member.Type == typeof(DateTime?))

                        {

                            // If member is nullable, convert it to DateTime so you can access the Date property.

                            Expression memberDate = (member.Type == typeof(DateTime?))

                                ? Expression.Property(Expression.Convert(member, typeof(DateTime)), "Date")

                                : Expression.Property(member, "Date");

                            // Adjust the constant value to only its date portion.

                            var constantDate = Expression.Constant(((DateTime)((ConstantExpression)constant).Value).Date, typeof(DateTime));

                            comparison = Expression.Equal(memberDate, constantDate);

                        }

                        break;

                    case "dateisnot":

                        if (member.Type == typeof(DateTime) || member.Type == typeof(DateTime?))

                        {

                            Expression memberDate = (member.Type == typeof(DateTime?))

                                ? Expression.Property(Expression.Convert(member, typeof(DateTime)), "Date")

                                : Expression.Property(member, "Date");

                            var constantDate = Expression.Constant(((DateTime)((ConstantExpression)constant).Value).Date, typeof(DateTime));

                            comparison = Expression.NotEqual(memberDate, constantDate);

                        }

                        break;


                    case "dateafter":

                        if (member.Type == typeof(DateTime) || member.Type == typeof(DateTime?))

                        {

                            comparison = Expression.GreaterThanOrEqual(member, constant);

                        }

                        break;

                    case "datebetween":

                        if ((member.Type == typeof(DateTime) || member.Type == typeof(DateTime?)) && filter.Value.Contains(","))

                        {

                            var dates = filter.Value.Split(',');

                            if (dates.Length == 2)

                            {

                                var start = Expression.Constant(Convert.ChangeType(dates[0], memberType), member.Type);

                                var end = Expression.Constant(Convert.ChangeType(dates[1], memberType), member.Type);

                                var lowerBound = Expression.GreaterThanOrEqual(member, start);

                                var upperBound = Expression.LessThanOrEqual(member, end);

                                comparison = Expression.AndAlso(lowerBound, upperBound);

                            }

                        }

                        break;

                        // Add more cases for different operations as needed

                }

                if (comparison != null)

                {

                    expression = expression == null ? comparison : Expression.AndAlso(expression, comparison);

                }

            }

            if (expression == null)

            {

                return source;

            }

            var lambda = Expression.Lambda<Func<T, bool>>(expression, parameter);

            return source.Where(lambda);

        }
    }
}
