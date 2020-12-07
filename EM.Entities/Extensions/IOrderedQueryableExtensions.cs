using EM.DTO.Common;
using EM.Utilities.Extensions;
using LinqKit;
using System;
using System.Linq;
using System.Linq.Expressions;

namespace EM.Entities.Extensions
{
    public static class IOrderedQueryableExtensions
    {
        public static IOrderedQueryable<T> Sort<T, TSelect>(this IOrderedQueryable<T> query, Expression<Func<T, TSelect>> selector, SortDTO sortDTO)
        {
            if (!(selector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{selector}' does not refer to a method");
            }

            string propName = me.Member.Name.FormatCamelCase();
            bool filterBy = propName == sortDTO?.SortColumn;
            return sortDTO?.SortDescending ?? false ? query.ThenByDescending(x => filterBy ? selector.Invoke(x) : default) : query.ThenBy(x => filterBy ? selector.Invoke(x) : default);
        }

        public static IOrderedQueryable<T> Sort<T, TSelect>(this IOrderedQueryable<T> query, Expression<Func<T, TSelect>> selector, bool descending)
        {
            if (!(selector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{selector}' does not refer to a method");
            }

            string propName = me.Member.Name.FormatCamelCase();
            return descending ? query.ThenByDescending(selector) : query.ThenBy(selector);
        }

        public static IOrderedQueryable<T> Sort<T, TSelect>(this IOrderedQueryable<T> query, Expression<Func<T, TSelect>> selector, bool include, bool descending)
        {
            if (!(selector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{selector}' does not refer to a method");
            }

            string propName = me.Member.Name.FormatCamelCase();
            return descending ? query.ThenByDescending(x => include ? selector.Invoke(x) : default) : query.ThenBy(x => include ? selector.Invoke(x) : default);
        }
    }
}
