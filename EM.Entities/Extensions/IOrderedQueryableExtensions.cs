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
            // TODO simplify to:
            //return query.Sort(selector, selector, sortDTO);

            if (!(selector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{selector}' does not refer to a method");
            }
            if (sortDTO == null)
            {
                return query;
            }

            string propName = me.Member.Name.FormatCamelCase();
            bool sortBy = propName == sortDTO?.SortColumn;
            return sortDTO?.SortDescending ?? false ?
                query.ThenByDescending(x => sortBy ? selector.Invoke(x) : default) :
                query.ThenBy(x => sortBy ? selector.Invoke(x) : default);
        }

        public static IOrderedQueryable<T> Sort<T, TSelect, TValue>(this IOrderedQueryable<T> query,
            Expression<Func<T, TSelect>> propSelector,
            Expression<Func<T, TValue>> valueSelector,
            SortDTO sortDTO)
        {
            if (!(propSelector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{propSelector}' does not refer to a method");
            }
            if (sortDTO == null)
            {
                return query;
            }

            string propName = me.Member.Name.FormatCamelCase();
            // TODO simplify to:
            //return query.Sort(propName, valueSelector, sortDTO);
            bool sortBy = propName == sortDTO?.SortColumn;
            return sortDTO?.SortDescending ?? false ?
                query.ThenByDescending(x => sortBy ? valueSelector.Invoke(x) : default) :
                query.ThenBy(x => sortBy ? valueSelector.Invoke(x) : default);
        }

        public static IOrderedQueryable<T> Sort<T, TSelect>(this IOrderedQueryable<T> query, Expression<Func<T, TSelect>> selector, bool descending)
        {
            if (!(selector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{selector}' does not refer to a method");
            }

            return descending
                ? query.ThenByDescending(selector)
                : query.ThenBy(selector);
        }

        public static IOrderedQueryable<T> Sort<T, TSelect>(this IOrderedQueryable<T> query, Expression<Func<T, TSelect>> selector, bool include, bool descending)
        {
            if (!(selector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{selector}' does not refer to a method");
            }

            string propName = me.Member.Name.FormatCamelCase();
            return descending
                ? query.ThenByDescending(x => include ? selector.Invoke(x) : default)
                : query.ThenBy(x => include ? selector.Invoke(x) : default);
        }

        public static IOrderedQueryable<T> Sort<T, TSelect>(
            this IOrderedQueryable<T> query,
            string propName,
            Expression<Func<T, TSelect>> keySelector,
            SortDTO sortDto)
        {
            if (sortDto?.SortColumn == propName)
            {
                return sortDto.SortDescending
                    ? query.ThenByDescending(keySelector)
                    : query.ThenBy(keySelector);
            }

            return query;
        }
    }
}
