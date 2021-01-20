using EM.BusinessLogic.Transactions.Queries;
using EM.DTO.Common;
using EM.Utilities.Extensions;
using LinqKit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace EM.Entities.Extensions
{
    public static class IOrderedQueryableExtensions
    {
        public static IQueryable<TQuery> Where<TQuery, TOut>(this IQueryable<TQuery> query,
            Expression<Func<TOut, object>> propSelector,
            Expression<Func<TQuery, string>> valueSelector,
            Dictionary<string, List<string>> filters)
        {
            if (!(propSelector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{propSelector}' does not refer to a method");
            }

            string propName = me.Member.Name.FormatCamelCase();
            string value = filters != null && filters.TryGetValue(propName, out List<string> values) && values.Any() ? values.FirstOrDefault() : null;
            value = string.IsNullOrWhiteSpace(value) ? null : value.Trim().ToUpper();
            return query.Where(x => valueSelector.Invoke(x).ToUpper().Contains(value));
        }

        public static IQueryable<TQuery> Where<TQuery, TOut>(this IQueryable<TQuery> query,
            Expression<Func<TOut, object>> propSelector,
            Expression<Func<TQuery, decimal>> valueSelector,
            Dictionary<string, List<string>> filters)
        {
            if (!(propSelector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{propSelector}' does not refer to a method");
            }

            string propName = me.Member.Name.FormatCamelCase();
            decimal? value = filters != null &&
                filters.TryGetValue(propName, out List<string> values) &&
                values.Any() &&
                decimal.TryParse(values.FirstOrDefault(), out decimal dValue) ? dValue : (decimal?)null;


            return query.Where(x => valueSelector.Invoke(x) == value);
        }

        public static IQueryable<TQuery> Where<TQuery, TOut, TEnum>(this IQueryable<TQuery> query,
            Expression<Func<TOut, object>> propSelector,
            Expression<Func<TQuery, TEnum>> valueSelector,
            Dictionary<string, List<string>> filters,
            Expression<Func<TEnum, TEnum, bool>> enumComparator)
            where TEnum : struct, Enum
        {
            if (!(propSelector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{propSelector}' does not refer to a method");
            }

            string propName = me.Member.Name.FormatCamelCase();

            Type tenum = Nullable.GetUnderlyingType(typeof(TEnum)) ?? typeof(TEnum); // Nullable check

            List<TEnum> enums = filters != null && filters.TryGetValue(propName, out List<string> enumStrings) && enumStrings.Any() ?
                enumStrings.Select(es => Enum.Parse(tenum, es)).OfType<TEnum>().ToList() : null;

            foreach (TEnum e in Enum.GetValues(tenum).OfType<TEnum>())
            {
                bool nullCheck = enums == null; // Null check is important because we don't want the valueSelector to execute if no filter
                bool include = enums?.Contains(e) ?? true;
                query = query.Where(x => !nullCheck && enumComparator.Invoke(valueSelector.Invoke(x), e) ? include : false);
            }

            return query;
        }

        public static IOrderedQueryable<TQuery> OrderBy<TQuery, TOut>(this IOrderedQueryable<TQuery> query,
            Expression<Func<TOut, object>> propSelector,
            Expression<Func<TQuery, string>> valueSelector,
            SortDTO sortDTO)
        {
            if (!(propSelector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{propSelector}' does not refer to a method");
            }

            string propName = me.Member.Name.FormatCamelCase();
            bool sort = sortDTO?.SortColumn == propName;
            if (sortDTO?.SortDescending == true)
            {
                return query.ThenByDescending(x => sort ? valueSelector.Invoke(x) : null);
            }
            else
            {
                return query.ThenBy(x => sort ? valueSelector.Invoke(x) : null);
            }
        }

        public static IOrderedQueryable<TQuery> OrderBy<TQuery, TOut>(this IOrderedQueryable<TQuery> orderQuery,
            Expression<Func<TOut, object>> propSelector, Expression<Func<TQuery, decimal>> valueSelector,
            SortDTO sortDTO)
        {
            if (!(propSelector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{propSelector}' does not refer to a method");
            }

            string propName = me.Member.Name.FormatCamelCase();
            bool filterBy = propName == sortDTO?.SortColumn;
            if (sortDTO?.SortDescending == true)
            {
                return orderQuery.ThenByDescending(x => filterBy ? valueSelector.Invoke(x) : 0);
            }
            else
            {
                return orderQuery.ThenBy(x => filterBy ? valueSelector.Invoke(x) : 0);
            }
        }

        public static IOrderedQueryable<TQuery> OrderBy<TQuery, TOut, TEnum>(this IOrderedQueryable<TQuery> query,
            Expression<Func<TOut, object>> propSelector,
            Expression<Func<TQuery, TEnum>> valueSelector,
            SortDTO sortDTO)
            where TEnum : struct, Enum
        {
            if (!(propSelector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{propSelector}' does not refer to a method");
            }

            string propName = me.Member.Name.FormatCamelCase();
            bool sort = sortDTO?.SortColumn == propName;
            if (sortDTO?.SortDescending == true)
            {
                return query.ThenByDescending(x => sort ? valueSelector.Invoke(x) : (TEnum?)null);
            }
            else
            {
                return query.ThenBy(x => sort ? valueSelector.Invoke(x) : (TEnum?)null);
            }
        }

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
