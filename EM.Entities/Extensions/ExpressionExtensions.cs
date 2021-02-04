using EM.Utilities.Extensions;
using LinqKit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace EM.Entities.Extensions
{
    internal static class ExpressionExtensions
    {
        public static Expression<Func<T, bool>> AndDecimalFilter<T>(this Expression<Func<T, bool>> exp, Expression<Func<T, decimal>> selector, Dictionary<string, List<string>> filters)
        {
            return exp.And(DecimalFilter(selector, filters));
        }

        public static Expression<Func<T, bool>> AndStringFilter<T>(this Expression<Func<T, bool>> exp, Expression<Func<T, string>> selector, Dictionary<string, List<string>> filters)
        {
            return exp.And(StringFilter(selector, filters));
        }

        public static Expression<Func<T, bool>> OrStringFilter<T>(this Expression<Func<T, bool>> exp, Expression<Func<T, string>> selector, Dictionary<string, List<string>> filters)
        {
            return exp.Or(StringFilter(selector, filters));
        }

        public static Expression<Func<T, bool>> AndEnumStringFilter<T>(this Expression<Func<T, bool>> exp, Expression<Func<T, string>> selector, Dictionary<string, List<string>> filters)
        {
            if (!(selector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{selector}' does not refer to a method");
            }

            string propName = me.Member.Name.FormatCamelCase();
            List<string> filterValues = filters != null && filters.TryGetValue(propName, out List<string> values) && values.Any() ? values : null;
            Expression<Func<T, bool>> predicate = PredicateBuilder.False<T>();
            bool nullCheck = filterValues == null;
            foreach (string pred in filterValues ?? new List<string>())
            {
                predicate = predicate.Or(x => selector.Invoke(x) == pred);
            }

            return exp.And(x => nullCheck || predicate.Invoke(x));
        }

        public static Expression<Func<T, bool>> AndNumberExactFilter<T>(this Expression<Func<T, bool>> exp, Expression<Func<T, int>> selector, Dictionary<string, List<string>> filters)
        {
            return exp.And(NumberExactFilter(selector, filters));
        }

        public static Expression<Func<T, bool>> AndNumberExactFilter<T>(this Expression<Func<T, bool>> exp, Expression<Func<T, int?>> selector, Dictionary<string, List<string>> filters)
        {
            return exp.And(NumberExactFilter(selector, filters));
        }

        public static Expression<Func<T, bool>> AndNumberExactFilter<T>(this Expression<Func<T, bool>> exp, Expression<Func<T, decimal?>> selector, Dictionary<string, List<string>> filters)
        {
            return exp.And(NumberExactFilter(selector, filters));
        }

        public static Expression<Func<T, bool>> AndDateFilter<T>(this Expression<Func<T, bool>> exp, Expression<Func<T, DateTime>> selector, Dictionary<string, List<string>> filters)
        {
            if (!(selector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{selector}' does not refer to a method");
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

            return exp.And(x => start == null && end == null ||
              (start == null && selector.Invoke(x) <= end) ||
              (start <= selector.Invoke(x) && end == null) ||
              (start <= selector.Invoke(x) && selector.Invoke(x) <= end));
        }

        public static Expression<Func<T, bool>> AndDateFilter<T>(this Expression<Func<T, bool>> exp, Expression<Func<T, DateTimeOffset>> selector, Dictionary<string, List<string>> filters)
        {
            if (!(selector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{selector}' does not refer to a method");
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

            return exp.And(x => start == null && end == null ||
              (start == null && selector.Invoke(x) <= end) ||
              (start <= selector.Invoke(x) && end == null) ||
              (start <= selector.Invoke(x) && selector.Invoke(x) <= end));
        }

        public static Expression<Func<T, bool>> AndDateFilter<T>(this Expression<Func<T, bool>> exp, Expression<Func<T, DateTime?>> selector, Dictionary<string, List<string>> filters)
        {
            if (!(selector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{selector}' does not refer to a method");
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

            return exp.And(x => start == null && end == null ||
              (selector.Invoke(x).HasValue && start == null && selector.Invoke(x) <= end) ||
              (selector.Invoke(x).HasValue && start <= selector.Invoke(x) && end == null) ||
              (selector.Invoke(x).HasValue && start <= selector.Invoke(x) && selector.Invoke(x) <= end));
        }

        public static Expression<Func<T, bool>> AndDateFilter<T>(this Expression<Func<T, bool>> exp, Expression<Func<T, DateTimeOffset?>> selector, Dictionary<string, List<string>> filters)
        {
            if (!(selector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{selector}' does not refer to a method");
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

            return exp.And(x => start == null && end == null ||
              (selector.Invoke(x).HasValue && start == null && selector.Invoke(x) <= end) ||
              (selector.Invoke(x).HasValue && start <= selector.Invoke(x) && end == null) ||
              (selector.Invoke(x).HasValue && start <= selector.Invoke(x) && selector.Invoke(x) <= end));
        }

        public static Expression<Func<T, bool>> AndEnumFilter<T, TEnum>(this Expression<Func<T, bool>> exp,
            Expression<Func<T, TEnum>> selector,
            Expression<Func<T, TEnum, bool>> comparator,
            Dictionary<string, List<string>> filters)
            where TEnum : struct, Enum
        {
            return exp.And(EnumFilter(selector, comparator, filters));
        }

        public static Expression<Func<T, bool>> AndEnumFilter<T, TEnum>(this Expression<Func<T, bool>> exp,
            Expression<Func<T, TEnum?>> selector,
            Expression<Func<T, TEnum, bool>> comparator,
            Dictionary<string, List<string>> filters)
            where TEnum : struct, Enum
        {
            return exp.And(EnumFilter(selector, comparator, filters));
        }

        public static Expression<Func<T, bool>> AndEnumFilter<T, TEnum>(this Expression<Func<T, bool>> exp,
            Expression<Func<T, object>> selector,
            Expression<Func<T, TEnum, bool>> comparator,
            Dictionary<string, List<string>> filters)
            where TEnum : struct, Enum
        {
            return exp.And(EnumFilter(selector, comparator, filters));
        }

        public static Expression<Func<T, bool>> OrEnumFilter<T, TEnum>(this Expression<Func<T, bool>> exp,
            Expression<Func<T, TEnum>> selector,
            Expression<Func<T, TEnum, bool>> comparator,
            Dictionary<string, List<string>> filters)
            where TEnum : struct, Enum
        {
            return exp.Or(EnumFilter(selector, comparator, filters));
        }

        public static Expression<Func<T, bool>> OrEnumFilter<T, TEnum>(this Expression<Func<T, bool>> exp,
            string propertyName,
            Expression<Func<T, TEnum, bool>> comparator,
            Dictionary<string, List<string>> filters)
            where TEnum : struct, Enum
        {
            return exp.Or(EnumFilter(propertyName, comparator, filters));
        }

        private static Expression<Func<T, bool>> DecimalFilter<T>(Expression<Func<T, decimal>> selector, Dictionary<string, List<string>> filters)
        {
            if (!(selector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{selector}' does not refer to a method");
            }

            string propName = me.Member.Name.FormatCamelCase();
            decimal filterValue = filters != null && filters.TryGetValue(propName, out List<string> values) && values.Any()
                ? values.First().ToDecimal()
                : default;
            return x => filterValue == default || selector.Invoke(x) != default && selector.Invoke(x).Equals(filterValue);
        }

        private static Expression<Func<T, bool>> StringFilter<T>(Expression<Func<T, string>> selector, Dictionary<string, List<string>> filters)
        {
            if (!(selector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{selector}' does not refer to a method");
            }

            string propName = me.Member.Name.FormatCamelCase();
            string filterValue = filters != null && filters.TryGetValue(propName, out List<string> values) && values.Any() ? values.FirstOrDefault()?.ToUpper().Trim() : null;
            return x => filterValue == null || selector.Invoke(x) != null && selector.Invoke(x).ToUpper().Contains(filterValue);
        }

        private static Expression<Func<T, bool>> NumberExactFilter<T>(Expression<Func<T, int>> selector, Dictionary<string, List<string>> filters)
        {
            if (!(selector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{selector}' does not refer to a method");
            }

            string propName = me.Member.Name.FormatCamelCase();
            string filterValueString = filters != null && filters.TryGetValue(propName, out List<string> values) && values.Any() ? values.FirstOrDefault()?.ToUpper().Trim() : null;
            bool successfulConversion = int.TryParse(filterValueString, out int filterValue);
            return x => filterValueString == null || (successfulConversion && selector.Invoke(x) == filterValue);
        }

        private static Expression<Func<T, bool>> NumberExactFilter<T>(Expression<Func<T, int?>> selector, Dictionary<string, List<string>> filters)
        {
            if (!(selector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{selector}' does not refer to a method");
            }

            string propName = me.Member.Name.FormatCamelCase();
            string filterValueString = filters != null && filters.TryGetValue(propName, out List<string> values) && values.Any() ? values.FirstOrDefault()?.ToUpper().Trim() : null;
            bool successfulConversion = int.TryParse(filterValueString, out int filterValue);
            return x => filterValueString == null || (successfulConversion && selector.Invoke(x) == filterValue);
        }

        private static Expression<Func<T, bool>> NumberExactFilter<T>(Expression<Func<T, decimal?>> selector, Dictionary<string, List<string>> filters)
        {
            if (!(selector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{selector}' does not refer to a method");
            }

            string propName = me.Member.Name.FormatCamelCase();
            string filterValueString = filters != null && filters.TryGetValue(propName, out List<string> values) && values.Any() ? values.FirstOrDefault()?.ToUpper().Trim() : null;
            bool successfulConversion = int.TryParse(filterValueString, out int filterValue);
            return x => filterValueString == null || (successfulConversion && selector.Invoke(x) == filterValue);
        }

        private static Expression<Func<T, bool>> EnumFilter<T, TEnum>(Expression<Func<T, TEnum>> selector,
            Expression<Func<T, TEnum, bool>> comparator,
            Dictionary<string, List<string>> filters)
            where TEnum : struct, Enum
        {
            if (!(selector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{selector}' does not refer to a method");
            }

            string propName = me.Member.Name.FormatCamelCase();
            return EnumFilter(propName, comparator, filters);
        }

        private static Expression<Func<T, bool>> EnumFilter<T, TEnum>(Expression<Func<T, TEnum?>> selector,
            Expression<Func<T, TEnum, bool>> comparator,
            Dictionary<string, List<string>> filters)
            where TEnum : struct, Enum
        {
            if (!(selector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{selector}' does not refer to a method");
            }

            string propName = me.Member.Name.FormatCamelCase();
            return EnumFilter(propName, comparator, filters);
        }

        private static Expression<Func<T, bool>> EnumFilter<T, TEnum>(Expression<Func<T, object>> selector,
            Expression<Func<T, TEnum, bool>> comparator,
            Dictionary<string, List<string>> filters)
        {
            if (!(selector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{selector}' does not refer to a method");
            }

            string propName = me.Member.Name.FormatCamelCase();
            return EnumFilter(propName, comparator, filters);
        }

        private static Expression<Func<T, bool>> EnumFilter<T, TEnum>(string propName,
            Expression<Func<T, TEnum, bool>> comparator,
            Dictionary<string, List<string>> filters)
        {
            Type tenum = Nullable.GetUnderlyingType(typeof(TEnum)) ?? typeof(TEnum); // Nullable check

            List<TEnum> enums = filters != null && filters.TryGetValue(propName, out List<string> enumStrings) && enumStrings.Any() ?
                enumStrings.Select(es => Enum.Parse(tenum, es)).OfType<TEnum>().ToList() : null;

            bool nullcheck = enums == null;
            Expression<Func<T, bool>> pred = x => nullcheck;

            Expression<Func<T, bool>> enumCheck = Enum.GetValues(tenum)
                .OfType<TEnum>()
                .Select(x =>
                {
                    bool contains = enums?.Contains(x) ?? false;
                    Expression<Func<T, bool>> e = x1 => comparator.Invoke(x1, x) ? contains : false;
                    return e;
                })
                .Aggregate((e1, e2) => e1.Or(e2));
            return pred.Or(enumCheck);
        }
    }
}
