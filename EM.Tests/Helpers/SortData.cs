using EM.DTO.Common;
using EM.Utilities.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace EM.Tests.Helpers
{
    public class SortData<T>
    {
        public SortDTO SortDTO { get; set; }
        public List<T> Data { get; set; }
        public List<T> Expecation { get; set; }


        public static IEnumerable<SortData<T>> StringSort(Expression<Func<T, string>> propSelector, Func<string, T> propSetter)
        {
            if (!(propSelector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{propSelector}' does not refer to a method");
            }

            string propName = me.Member.Name;
            return StringSort(propName, propSelector.Compile(), propSetter);
        }

        public static IEnumerable<SortData<T>> StringSort(string column, Func<T, object> expectedSort, Func<string, T> generator)
        {
            return Sort(column, expectedSort,
                new string[] { "b", "a", "c" }.Select(generator).ToList());
        }

        public static IEnumerable<SortData<T>> NumberSort(Expression<Func<T, int>> propSelector, Func<int, T> propSetter)
        {
            if (!(propSelector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{propSelector}' does not refer to a method");
            }

            string propName = me.Member.Name;
            return NumberSort(propName, propSelector.Compile(), propSetter);
        }

        public static IEnumerable<SortData<T>> NumberSort(Expression<Func<T, int?>> propSelector, Func<int, T> propSetter)
        {
            if (!(propSelector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{propSelector}' does not refer to a method");
            }

            string propName = me.Member.Name;
            return NumberSort(propName, propSelector.Compile(), propSetter);
        }

        public static IEnumerable<SortData<T>> NumberSort(Expression<Func<T, decimal?>> propSelector, Func<decimal, T> propSetter)
        {
            if (!(propSelector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{propSelector}' does not refer to a method");
            }

            string propName = me.Member.Name;
            return NumberSort(propName, propSelector.Compile(), propSetter);
        }
      
        public static IEnumerable<SortData<T>> NumberSort(Expression<Func<T, decimal>> propSelector, Func<decimal, T> propSetter)
        {
            if (!(propSelector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{propSelector}' does not refer to a method");
            }

            string propName = me.Member.Name;
            return NumberSort(propName, propSelector.Compile(), propSetter);
        }

        public static IEnumerable<SortData<T>> NumberSort(string column, Func<T, decimal?> expectedSort, Func<decimal, T> generator)
        {
            return Sort(column, expectedSort, new decimal[] { 2, 1, 3 }.Select(generator).ToList());
        }
        
        public static IEnumerable<SortData<T>> NumberSort(string column, Func<T, decimal> expectedSort, Func<decimal, T> generator)
        {
            return Sort(column, expectedSort, new decimal[] { 2, 1, 3 }.Select(generator).ToList());
        }

        public static IEnumerable<SortData<T>> NumberSort(string column, Func<T, int> expectedSort, Func<int, T> generator)
        {
            return Sort(column, expectedSort, new int[] { 2, 1, 3 }.Select(generator).ToList());
        }

        public static IEnumerable<SortData<T>> NumberSort(string column, Func<T, int?> expectedSort, Func<int, T> generator)
        {
            return Sort(column, expectedSort, new int[] { 2, 1, 3 }.Select(generator).ToList());
        }

        public static IEnumerable<SortData<T>> EnumSort<TEnum>(Expression<Func<T, TEnum>> propSelector, Func<TEnum, T> propSetter)
            where TEnum : Enum
        {
            if (!(propSelector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{propSelector}' does not refer to a method");
            }

            string propName = me.Member.Name;
            return EnumSort(propName, propSelector.Compile(), propSetter);
        }

        public static IEnumerable<SortData<T>> EnumSort<TEnum>(Expression<Func<T, TEnum?>> propSelector, Func<TEnum?, T> propSetter)
            where TEnum : struct, Enum
        {
            if (!(propSelector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{propSelector}' does not refer to a method");
            }

            string propName = me.Member.Name;
            return EnumSort(propName, propSelector.Compile(), propSetter);
        }

        public static IEnumerable<SortData<T>> EnumSort<TEnum>(string column, Func<T, TEnum> expectedSort, Func<TEnum, T> generator)
            where TEnum : Enum
        {
            return Sort(column, expectedSort, Enums<TEnum>().Select(generator).ToList());
        }

        public static IEnumerable<SortData<T>> EnumSort<TEnum>(string column, Func<T, TEnum?> expectedSort, Func<TEnum?, T> generator)
            where TEnum : struct, Enum
        {
            return Sort(column, expectedSort, Enums<TEnum>().Select(x => generator(x)).ToList());
        }

        public static IEnumerable<SortData<T>> DateSort(Expression<Func<T, DateTime>> propSelector, Func<DateTime, T> propSetter)
        {
            if (!(propSelector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{propSelector}' does not refer to a method");
            }

            string propName = me.Member.Name;
            return DateSort(propName, DateTime.Now, x => propSelector.Compile()(x), x => propSetter(x));
        }

        public static IEnumerable<SortData<T>> DateSort(Expression<Func<T, DateTime?>> propSelector, Func<DateTime, T> propSetter)
        {
            if (!(propSelector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{propSelector}' does not refer to a method");
            }

            string propName = me.Member.Name;
            return DateSort(propName, DateTime.Now, x => propSelector.Compile()(x), x => propSetter(x));
        }

        public static IEnumerable<SortData<T>> DateSort(Expression<Func<T, DateTimeOffset?>> propSelector, Func<DateTimeOffset?, T> propSetter)
        {
            if (!(propSelector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{propSelector}' does not refer to a method");
            }

            string propName = me.Member.Name;
            return DateSort(propName, DateTimeOffset.Now, x => propSelector.Compile()(x), x => propSetter(x));
        }

        public static IEnumerable<SortData<T>> DateSort(string column, DateTime reference, Func<T, DateTime?> expectedSort, Func<DateTime, T> generator)
        {
            return Sort(column, expectedSort, new DateTime[] { reference.AddDays(-1), reference.AddDays(1), reference }.Select(generator).ToList());
        }

        public static IEnumerable<SortData<T>> DateSort(string column, DateTimeOffset reference, Func<T, DateTimeOffset?> expectedSort, Func<DateTimeOffset?, T> generator)
        {
            return Sort(column, expectedSort, new DateTimeOffset[] { reference.AddDays(-1), reference.AddDays(1), reference }.Select(x => generator(x)).ToList());
        }

        private static IEnumerable<SortData<T>> Sort<TSort>(string column, Func<T, TSort> expectedSort, List<T> data)
        {
            yield return new SortData<T>()
            {
                Data = data,
                Expecation = data.OrderByDescending(expectedSort).ToList(),
                SortDTO = new SortDTO()
                {
                    SortColumn = column.FormatCamelCase(),
                    SortDescending = true
                }
            };
            yield return new SortData<T>()
            {
                Data = data,
                Expecation = data.OrderBy(expectedSort).ToList(),
                SortDTO = new SortDTO()
                {
                    SortColumn = column.FormatCamelCase(),
                    SortDescending = false
                }
            };
        }

        private static IEnumerable<TEnum> Enums<TEnum>() where TEnum : Enum
        {
            return Enum.GetValues(typeof(TEnum)).OfType<TEnum>();
        }
    }
}
