using EM.DTO.Common;
using EM.Utilities.Extensions;
using LinqKit;
using Syncfusion.DocIO.DLS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Extensions
{
    internal static class ExpressionExtensions
    {
        public static Expression<Func<T, bool>> GetStringFilter<T>(this Expression<Func<T, bool>> exp, Expression<Func<T, string>> selector, Dictionary<string, List<string>> filters)
        {
            if (!(selector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{selector}' does not refer to a method");
            }

            string propName = me.Member.Name.FormatCamelCase();
            string filterValue = filters != null && filters.TryGetValue(propName, out List<string> values) && values.Any() ? values.FirstOrDefault().ToUpper().Trim() : null;
            return exp.And(x => filterValue == null || selector.Invoke(x).ToUpper().Contains(filterValue));
        }

        public static Expression<Func<T, bool>> GetDateFilter<T>(this Expression<Func<T, bool>> exp, Expression<Func<T, DateTime>> selector, Dictionary<string, List<string>> filters)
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

        public static Expression<Func<T, bool>> GetDateFilter<T>(this Expression<Func<T, bool>> exp, Expression<Func<T, DateTimeOffset>> selector, Dictionary<string, List<string>> filters)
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

        public static Expression<Func<T, bool>> GetDateFilter<T>(this Expression<Func<T, bool>> exp, Expression<Func<T, DateTime?>> selector, Dictionary<string, List<string>> filters)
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

        public static Expression<Func<T, bool>> GetDateFilter<T>(this Expression<Func<T, bool>> exp, Expression<Func<T, DateTimeOffset?>> selector, Dictionary<string, List<string>> filters)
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

        public static Expression<Func<T, bool>> GetEnumFilter<T, TEnum>(this Expression<Func<T, bool>> exp,
            Expression<Func<T, TEnum>> selector,
            Expression<Func<T, TEnum, bool>> comparator,
            Dictionary<string, List<string>> filters)
            where TEnum : struct, Enum
        {
            if (!(selector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{selector}' does not refer to a method");
            }

            string propName = me.Member.Name.FormatCamelCase();

            List<TEnum> enums = filters != null && filters.TryGetValue(propName, out List<string> enumStrings) && enumStrings.Any() ?
                enumStrings.Select(es => Enum.Parse(typeof(TEnum), es)).OfType<TEnum>().ToList() : null;

            bool nullcheck = enums == null;
            Expression<Func<T, bool>> pred = x => nullcheck;

            var enumCheck = Enum.GetValues(typeof(TEnum))
                .OfType<TEnum>()
                .Select(x =>
                {
                    bool contains = enums?.Contains(x) ?? false;
                    Expression<Func<T, bool>> e = x1 => comparator.Invoke(x1, x) ? contains : false;
                    return e;
                })
                .Aggregate((e1, e2) => e1.Or(e2));

            return exp.And(pred.Or(enumCheck));
        }
    }
}
