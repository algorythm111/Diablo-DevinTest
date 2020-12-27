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


        public static IEnumerable<SortData<TSort>> StringSort<TSort>(string column, Func<TSort, object> expectedSort, Func<string, TSort> generator)
        {
            return Sort<TSort>(column, expectedSort,
                new string[] { "b", "a", "c" }.Select(generator).ToList());
        }

        public static IEnumerable<SortData<TSort>> NumberSort<TSort>(string column, Func<TSort, object> expectedSort, Func<int, TSort> generator)
        {
            return Sort<TSort>(column, expectedSort,
                new int[] { 2, 1, 3 }.Select(generator).ToList());
        }

        public static IEnumerable<SortData<TSort>> EnumSort<TSort, TEnum>(string column, Func<TSort, object> expectedSort, Func<TEnum, TSort> generator)
            where TEnum : Enum
        {
            return Sort<TSort>(column, expectedSort, Enums<TEnum>().Select(generator).ToList());
        }

        public static IEnumerable<SortData<TSort>> DateSort<TSort>(string column, DateTime reference, Func<TSort, object> expectedSort, Func<DateTime, TSort> generator)
        {
            return Sort<TSort>(column, expectedSort, new DateTime[] { reference.AddDays(-1), reference.AddDays(1), reference }.Select(generator).ToList());
        }

        private static IEnumerable<SortData<T>> Sort<T>(string column, Func<T, object> expectedSort, List<T> data)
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

        private static IEnumerable<T> Enums<T>() where T : Enum
        {
            return Enum.GetValues(typeof(T)).OfType<T>();
        }
    }
}
