using EM.BusinessLogic.Transactions.Queries;
using EM.DTO.Common;
using EM.Utilities.Extensions;
using LinqKit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime;
using System.Runtime.InteropServices.ComTypes;

namespace EM.Entities.Extensions
{
    public static class IOrderedQueryableExtensions
    {
        public static IQueryable<TQuery> Where<TQuery, TProp>(this IQueryable<TQuery> query,
            Expression<Func<TQuery, TProp>> propSelector,
            Expression<Func<TQuery, string>> valueSelector,
            Dictionary<string, List<string>> filters,
            bool shortCircuitNullFilter = true,
            bool shortCircuitNullFilterValue = true)
        {
            return query.Where<TQuery, TProp, TQuery>(propSelector, valueSelector, filters, shortCircuitNullFilter, shortCircuitNullFilterValue);
        }

        public static IQueryable<TQuery> Where<TQuery, TProp, TOut>(this IQueryable<TQuery> query,
            Expression<Func<TOut, TProp>> propSelector,
            Expression<Func<TQuery, string>> valueSelector,
            Dictionary<string, List<string>> filters,
            bool shortCircuitNullFilter = true,
            bool shortCircuitNullFilterValue = true)
        {
            if (!(propSelector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{propSelector}' does not refer to a method");
            }
            if (filters == null && shortCircuitNullFilter)
            {
                return query;
            }

            string propName = me.Member.Name.FormatCamelCase();
            string filterValue = filters != null && filters.TryGetValue(propName, out List<string> values) && values.Any() ? values.FirstOrDefault()?.ToUpper().Trim() : null;
            if (string.IsNullOrEmpty(filterValue) && shortCircuitNullFilterValue)
            {
                return query;
            }

            return query.Where(x => filterValue == null || valueSelector.Invoke(x) != null && valueSelector.Invoke(x).ToUpper().Contains(filterValue));
        }

        public static IQueryable<TQuery> Where<TQuery, TProp>(this IQueryable<TQuery> query,
            Expression<Func<TQuery, TProp>> propSelector,
            Expression<Func<TQuery, decimal?>> valueSelector,
            Dictionary<string, List<string>> filters,
            bool shortCircuitNullFilter = true,
            bool shortCircuitNullFilterValue = true)
        {
            return query.Where<TQuery, TProp, TQuery>(propSelector, valueSelector, filters, shortCircuitNullFilter, shortCircuitNullFilterValue);
        }

        public static IQueryable<TQuery> Where<TQuery, TProp, TOut>(this IQueryable<TQuery> query,
            Expression<Func<TOut, TProp>> propSelector,
            Expression<Func<TQuery, decimal?>> valueSelector,
            Dictionary<string, List<string>> filters,
            bool shortCircuitNullFilter = true,
            bool shortCircuitNullFilterValue = true)
        {
            if (!(propSelector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{propSelector}' does not refer to a method");
            }

            if (filters == null && shortCircuitNullFilter)
            {
                return query;
            }

            string propName = me.Member.Name.FormatCamelCase();

            List<string> values = null;
            bool filter = filters != null && filters.TryGetValue(propName, out values) && values.Any();
            decimal? value = null;
            if (!filter && shortCircuitNullFilterValue)
            {
                return query;
            }

            value = decimal.TryParse(values?.FirstOrDefault(), out decimal dValue) ? dValue : (decimal?)null;
            return query.Where(x => !filter || (value != null && valueSelector.Invoke(x) == value));
        }

        public static IQueryable<TQuery> Where<TQuery, TProp>(this IQueryable<TQuery> query,
            Expression<Func<TQuery, TProp?>> propSelector,
            Expression<Func<TQuery, int?>> valueSelector,
            Dictionary<string, List<string>> filters,
            bool shortCircuitNullFilter = true,
            bool shortCircuitNullFilterValue = true)
            where TProp : struct
        {
            return query.Where<TQuery, TProp, TQuery>(propSelector, valueSelector, filters, shortCircuitNullFilter, shortCircuitNullFilterValue);
        }

        public static IQueryable<TQuery> Where<TQuery, TProp>(this IQueryable<TQuery> query,
            Expression<Func<TQuery, TProp>> propSelector,
            Expression<Func<TQuery, int?>> valueSelector,
            Dictionary<string, List<string>> filters,
            bool shortCircuitNullFilter = true,
            bool shortCircuitNullFilterValue = true)
        {
            return query.Where<TQuery, TProp, TQuery>(propSelector, valueSelector, filters, shortCircuitNullFilter, shortCircuitNullFilterValue);
        }

        public static IQueryable<TQuery> Where<TQuery, TProp, TOut>(this IQueryable<TQuery> query,
            Expression<Func<TOut, TProp>> propSelector,
            Expression<Func<TQuery, int?>> valueSelector,
            Dictionary<string, List<string>> filters,
            bool shortCircuitNullFilter = true,
            bool shortCircuitNullFilterValue = true)
        {
            if (!(propSelector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{propSelector}' does not refer to a method");
            }
            if (filters == null && shortCircuitNullFilter)
            {
                return query;
            }

            string propName = me.Member.Name.FormatCamelCase();
            string filterValueString = filters != null && filters.TryGetValue(propName, out List<string> values) && values.Any() ? values.FirstOrDefault()?.ToUpper().Trim() : null;
            bool successfulConversion = int.TryParse(filterValueString, out int filterValue);

            if (!successfulConversion && shortCircuitNullFilterValue)
            {
                return query;
            }

            return query.Where(x => filterValueString == null || (successfulConversion && valueSelector.Invoke(x) == filterValue));
        }

        public static IQueryable<TQuery> Where<TQuery, TProp, TOut>(this IQueryable<TQuery> query,
            Expression<Func<TOut, TProp?>> propSelector,
            Expression<Func<TQuery, int?>> valueSelector,
            Dictionary<string, List<string>> filters,
            bool shortCircuitNullFilter = true,
            bool shortCircuitNullFilterValue = true)
            where TProp : struct
        {
            if (!(propSelector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{propSelector}' does not refer to a method");
            }
            if (filters == null && shortCircuitNullFilter)
            {
                return query;
            }

            string propName = me.Member.Name.FormatCamelCase();
            string filterValueString = filters != null && filters.TryGetValue(propName, out List<string> values) && values.Any() ? values.FirstOrDefault()?.ToUpper().Trim() : null;
            bool successfulConversion = int.TryParse(filterValueString, out int filterValue);

            if (!successfulConversion && shortCircuitNullFilterValue)
            {
                return query;
            }

            return query.Where(x => filterValueString == null || (successfulConversion && valueSelector.Invoke(x) == filterValue));
        }

        public static IQueryable<TQuery> Where<TQuery, TProp>(this IQueryable<TQuery> query,
            Expression<Func<TQuery, TProp>> propSelector,
            Expression<Func<TQuery, DateTime?>> valueSelector,
            Dictionary<string, List<string>> filters,
            bool shortCircuitNullFilter = true,
            bool shortCircuitNullFilterValue = true)
        {
            return query.Where<TQuery, TProp, TQuery>(propSelector, valueSelector, filters, shortCircuitNullFilter, shortCircuitNullFilterValue);
        }

        public static IQueryable<TQuery> Where<TQuery, TProp, TOut>(this IQueryable<TQuery> query,
            Expression<Func<TOut, TProp>> propSelector,
            Expression<Func<TQuery, DateTime?>> valueSelector,
            Dictionary<string, List<string>> filters,
            bool shortCircuitNullFilter = true,
            bool shortCircuitNullFilterValue = true)
        {
            if (!(propSelector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{propSelector}' does not refer to a method");
            }
            if (filters == null && shortCircuitNullFilter)
            {
                return query;
            }

            string propName = me.Member.Name.FormatCamelCase();
            List<string> filterValue = filters != null && filters.TryGetValue(propName, out List<string> values) && values.Any() ? values : null;
            DateTime? start = null;
            DateTime? end = null;
            if (filterValue?.ElementAtOrDefault(0) != null && DateTime.TryParse(filterValue.ElementAtOrDefault(0), out DateTime a))
            {
                start = a;
            }
            if (filterValue?.ElementAtOrDefault(1) != null && DateTime.TryParse(filterValue.ElementAtOrDefault(1), out a))
            {
                end = a;
            }
            if (start == null && end == null && shortCircuitNullFilterValue)
            {
                return query;
            }

            return query.Where(x => (start == null && end == null) ||
                (valueSelector.Invoke(x).HasValue && start == null && valueSelector.Invoke(x) <= end && end != null) ||
                (valueSelector.Invoke(x).HasValue && start != null && start <= valueSelector.Invoke(x) && end == null) ||
                (valueSelector.Invoke(x).HasValue && start <= valueSelector.Invoke(x) && valueSelector.Invoke(x) <= end));
        }

        public static IQueryable<TQuery> Where<TQuery, TProp>(this IQueryable<TQuery> query,
            Expression<Func<TQuery, TProp>> propSelector,
            Expression<Func<TQuery, DateTimeOffset?>> valueSelector,
            Dictionary<string, List<string>> filters,
            bool shortCircuitNullFilter = true,
            bool shortCircuitNullFilterValue = true)
        {
            return query.Where<TQuery, TProp, TQuery>(propSelector, valueSelector, filters, shortCircuitNullFilter, shortCircuitNullFilterValue);
        }

        public static IQueryable<TQuery> Where<TQuery, TProp, TOut>(this IQueryable<TQuery> query,
            Expression<Func<TOut, TProp>> propSelector,
            Expression<Func<TQuery, DateTimeOffset?>> valueSelector,
            Dictionary<string, List<string>> filters,
            bool shortCircuitNullFilter = true,
            bool shortCircuitNullFilterValue = true)
        {
            if (!(propSelector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{propSelector}' does not refer to a method");
            }
            if (filters == null && shortCircuitNullFilter)
            {
                return query;
            }

            string propName = me.Member.Name.FormatCamelCase();
            List<string> filterValue = filters != null && filters.TryGetValue(propName, out List<string> values) && values.Any() ? values : null;
            DateTimeOffset? start = null;
            DateTimeOffset? end = null;

            if (filterValue?.ElementAtOrDefault(0) != null && DateTimeOffset.TryParse(filterValue.ElementAtOrDefault(0), out DateTimeOffset a))
            {
                start = a;
            }
            if (filterValue?.ElementAtOrDefault(1) != null && DateTimeOffset.TryParse(filterValue.ElementAtOrDefault(1), out a))
            {
                end = a;
            }
            if (start == null && end == null && shortCircuitNullFilterValue)
            {
                return query;
            }

            return query.Where(x => (start == null && end == null) ||
                (valueSelector.Invoke(x).HasValue && start == null && valueSelector.Invoke(x) <= end) ||
                (valueSelector.Invoke(x).HasValue && start <= valueSelector.Invoke(x) && end == null) ||
                (valueSelector.Invoke(x).HasValue && start <= valueSelector.Invoke(x) && valueSelector.Invoke(x) <= end));
        }

        public static IQueryable<TQuery> Where<TQuery, TProp, TEnum>(this IQueryable<TQuery> query,
            Expression<Func<TQuery, TProp>> propSelector,
            Expression<Func<TQuery, TEnum>> valueSelector,
            Dictionary<string, List<string>> filters,
            Expression<Func<TEnum, TEnum, bool>> enumComparator,
            bool shortCircuitNullFilter = true,
            bool shortCircuitNullFilterValue = true)
            where TEnum : struct, Enum
        {
            return query.Where<TQuery, TProp, TQuery, TEnum>(propSelector, valueSelector, filters, enumComparator, shortCircuitNullFilter, shortCircuitNullFilterValue);
        }

        public static IQueryable<TQuery> Where<TQuery, TProp, TOut, TEnum>(this IQueryable<TQuery> query,
            Expression<Func<TOut, TProp>> propSelector,
            Expression<Func<TQuery, TEnum>> valueSelector,
            Dictionary<string, List<string>> filters,
            Expression<Func<TEnum, TEnum, bool>> enumComparator,
            bool shortCircuitNullFilter = true,
            bool shortCircuitNullFilterValue = true)
            where TEnum : struct, Enum
        {
            if (!(propSelector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{propSelector}' does not refer to a method");
            }
            if (filters == null && shortCircuitNullFilter)
            {
                return query;
            }

            string propName = me.Member.Name.FormatCamelCase();

            Type tenum = Nullable.GetUnderlyingType(typeof(TEnum)) ?? typeof(TEnum); // Nullable check

            List<TEnum> enums = filters != null && filters.TryGetValue(propName, out List<string> enumStrings) && enumStrings.Any() ?
                enumStrings.Select(es => Enum.Parse(tenum, es)).OfType<TEnum>().ToList() : null;

            if (enums == null && shortCircuitNullFilterValue)
            {
                return query;
            }

            foreach (TEnum e in Enum.GetValues(tenum).OfType<TEnum>())
            {
                bool nullCheck = enums == null; // Null check is important because we don't want the valueSelector to execute if no filter
                bool include = enums?.Contains(e) ?? true;
                query = query.Where(x => !nullCheck && enumComparator.Invoke(valueSelector.Invoke(x), e) ? include : false);
            }

            return query;
        }

        public static IQueryable<TQuery> WhereSimpleEnum<TQuery, TProp>(this IQueryable<TQuery> query,
            Expression<Func<TQuery, TProp>> propSelector,
            Expression<Func<TQuery, string>> valueSelector,
            Dictionary<string, List<string>> filters,
            bool shortCircuitNullFilter = true,
            bool shortCircuitNullFilterValue = true)
        {
            return query.WhereSimpleEnum<TQuery, TQuery, TProp>(propSelector, valueSelector, filters, shortCircuitNullFilter, shortCircuitNullFilterValue);
        }

        public static IQueryable<TQuery> WhereSimpleEnum<TQuery, TOut, TProp>(this IQueryable<TQuery> query,
            Expression<Func<TOut, TProp>> propSelector,
            Expression<Func<TQuery, string>> valueSelector,
            Dictionary<string, List<string>> filters,
            bool shortCircuitNullFilter = true,
            bool shortCircuitNullFilterValue = true)
        {

            if (!(propSelector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{propSelector}' does not refer to a method");
            }
            if (filters == null && shortCircuitNullFilter)
            {
                return query;
            }

            string propName = me.Member.Name.FormatCamelCase();
            List<string> filterValues = filters != null && filters.TryGetValue(propName, out List<string> values) && values.Any() ? values : null;

            if (filterValues == null && shortCircuitNullFilterValue)
            {
                return query;
            }

            Expression<Func<TQuery, bool>> predicate = PredicateBuilder.False<TQuery>();
            bool nullCheck = filterValues == null;
            foreach (string pred in filterValues ?? new List<string>())
            {
                predicate = predicate.Or(x => valueSelector.Invoke(x) == pred);
            }

            return query.Where(x => nullCheck || predicate.Invoke(x));
        }

        public static IQueryable<TQuery> WhereEnum<TQuery, TProp, TValue, TEnum>(this IQueryable<TQuery> query,
            Expression<Func<TQuery, TProp>> propSelector,
            Expression<Func<TQuery, TValue>> valueSelector,
            Func<TEnum, TValue> enumConverter,
            Dictionary<string, List<string>> filters,
            Expression<Func<TValue, TValue, bool>> enumComparator,
            bool shortCircuitNullFilter = true,
            bool shortCircuitNullFilterValue = true)
            where TEnum : struct, Enum
        {
            return query.WhereEnum<TQuery, TQuery, TProp, TValue, TEnum>(propSelector,
                valueSelector,
                enumConverter,
                filters,
                enumComparator,
                shortCircuitNullFilter,
                shortCircuitNullFilterValue);
        }

        public static IQueryable<TQuery> WhereEnum<TQuery, TOut, TProp, TValue, TEnum>(this IQueryable<TQuery> query,
            Expression<Func<TOut, TProp>> propSelector,
            Expression<Func<TQuery, TValue>> valueSelector,
            Func<TEnum, TValue> enumConverter,
            Dictionary<string, List<string>> filters,
            Expression<Func<TValue, TValue, bool>> enumComparator,
            bool shortCircuitNullFilter = true,
            bool shortCircuitNullFilterValue = true)
            where TEnum : struct, Enum
        {
            if (!(propSelector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{propSelector}' does not refer to a method");
            }
            if (filters == null && shortCircuitNullFilter)
            {
                return query;
            }

            string propName = me.Member.Name.FormatCamelCase();

            Type tenum = Nullable.GetUnderlyingType(typeof(TEnum)) ?? typeof(TEnum); // Nullable check

            List<TEnum> enums = filters != null && filters.TryGetValue(propName, out List<string> enumStrings) && enumStrings.Any() ?
                enumStrings.Select(es => Enum.Parse(tenum, es)).OfType<TEnum>().ToList() : null;

            bool nullcheck = enums == null;
            if (nullcheck && shortCircuitNullFilterValue)
            {
                return query;
            }

            Expression<Func<TQuery, bool>> enumCheck = Enum.GetValues(tenum)
                .OfType<TEnum>()
                .Select(x =>
                {
                    bool contains = enums?.Contains(x) ?? false;
                    TValue eValue = enumConverter(x);
                    Expression<Func<TQuery, bool>> e = x1 => enumComparator.Invoke(valueSelector.Invoke(x1), eValue) ? contains : false;
                    return e;
                })
                .Aggregate((e1, e2) => e1.Or(e2));

            return query.Where(x => nullcheck || enumCheck.Invoke(x));
        }

        public static IQueryable<TQuery> WhereSimpleEnum<TQuery, TProp, TEnum>(this IQueryable<TQuery> query,
            Expression<Func<TQuery, TProp>> propSelector,
            Func<TEnum, TProp> enumConverter,
            Dictionary<string, List<string>> filters,
            bool shortCircuitNullFilter = true,
            bool shortCircuitNullFilterValue = true)
            where TEnum : struct, Enum
        {
            if (!(propSelector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{propSelector}' does not refer to a method");
            }
            if (filters == null && shortCircuitNullFilter)
            {
                return query;
            }

            string propName = me.Member.Name.FormatCamelCase();
            var enumType = typeof(TEnum);
            List<TProp> enums = filters != null && filters.TryGetValue(propName, out List<string> enumStrings) && enumStrings.Any() ?
                enumStrings.Select(x => (TEnum)Enum.Parse(enumType, x)).Select(enumConverter).ToList() :
                null;

            if (enums == null && shortCircuitNullFilterValue)
            {
                return query;
            }
            else
            {
                return query.Where(x => enums.Contains(propSelector.Invoke(x)));
            }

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
            if (sortDTO == null)
            {
                return query;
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

        public static IOrderedQueryable<TQuery> OrderBy<TQuery, TProp, TValue>(this IOrderedQueryable<TQuery> orderQuery,
            Expression<Func<TQuery, TProp>> propSelector,
            Expression<Func<TQuery, TValue>> valueSelector,
            SortDTO sortDTO,
            bool shortCircuitNullSort = true,
            bool shortCircuitSortColumn = true)
        {
            return orderQuery.OrderBy<TQuery, TProp, TValue, TQuery>(propSelector, valueSelector, sortDTO, shortCircuitNullSort, shortCircuitSortColumn);
        }

        public static IOrderedQueryable<TQuery> OrderBy<TQuery, TProp, TValue, TOut>(this IOrderedQueryable<TQuery> orderQuery,
            Expression<Func<TOut, TProp>> propSelector,
            Expression<Func<TQuery, TValue>> valueSelector,
            SortDTO sortDTO,
            bool shortCircuitNullSort = true,
            bool shortCircuitSortColumn = true)
        {
            if (!(propSelector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{propSelector}' does not refer to a method");
            }
            if (sortDTO == null && shortCircuitNullSort)
            {
                return orderQuery;
            }

            string propName = me.Member.Name.FormatCamelCase();
            bool filterBy = propName == sortDTO?.SortColumn;
            if (!filterBy && shortCircuitSortColumn)
            {
                return orderQuery;
            }

            if (sortDTO?.SortDescending == true)
            {
                return orderQuery.ThenByDescending(x => filterBy ? valueSelector.Invoke(x) : default);
            }
            else
            {
                return orderQuery.ThenBy(x => filterBy ? valueSelector.Invoke(x) : default);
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
            if (sortDTO == null)
            {
                return query;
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
