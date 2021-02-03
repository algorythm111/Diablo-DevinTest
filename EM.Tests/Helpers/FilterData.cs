using AutoMapper.Internal;
using Castle.DynamicProxy.Generators.Emitters.SimpleAST;
using EM.Utilities.Extensions;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Xunit.Abstractions;

namespace EM.Tests.Helpers
{
    // DEV NOTE: Uncomment IXunitSerializable to generate an entry per data in Test Explorer. This is commented out
    // because enum filters cause large number of test cases and will slow down test explorer
    internal class FilterData<T> 
        //: IXunitSerializable
    {
        public string TestName { get; set; }
        public Dictionary<string, List<string>> Filter { get; set; }
        public List<T> Data { get; set; }
        public List<T> Expected { get; set; }

        public void Deserialize(IXunitSerializationInfo info)
        {
            this.TestName = info.GetValue<string>(nameof(TestName));
            this.Filter = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(info.GetValue<string>(nameof(Filter)));
            this.Data = JsonConvert.DeserializeObject<List<T>>(info.GetValue<string>(nameof(Data)));
            this.Expected = JsonConvert.DeserializeObject<List<T>>(info.GetValue<string>(nameof(Expected)));
        }

        public void Serialize(IXunitSerializationInfo info)
        {
            info.AddValue(nameof(TestName), this.TestName);
            info.AddValue(nameof(Filter), JsonConvert.SerializeObject(this.Filter));
            info.AddValue(nameof(Data), JsonConvert.SerializeObject(this.Data));
            info.AddValue(nameof(Expected), JsonConvert.SerializeObject(this.Expected));
        }

        public override string ToString()
        {
            return this.TestName;
        }

        public static FilterData<T> SimpleFilter_String(Expression<Func<T, string>> propSelector, Func<string, T> propSetter)
        {
            if (!(propSelector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{propSelector}' does not refer to a method");
            }

            string propName = me.Member.Name;
            return SimpleFilter_String($"Filter {propName} 1", propName.FormatCamelCase(), propSetter);
        }

        public static FilterData<T> SimpleFilter_String(string testName, string propertyName, Func<string, T> propSetter)
        {
            var match = propSetter("the Abc thing");
            var noMatch = propSetter("noMatch");
            return new FilterData<T>()
            {
                TestName = testName,
                Filter = new Dictionary<string, List<string>>() { { propertyName.FormatCamelCase(), new List<string>() { "abc" } } },
                Data = new List<T>() { match, noMatch },
                Expected = new List<T>() { match }
            };
        }

        public static FilterData<T> SimpleFilter_Number(Expression<Func<T, int>> propSelector, Func<int, T> propSetter)
        {
            if (!(propSelector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{propSelector}' does not refer to a method");
            }

            string propName = me.Member.Name;
            return SimpleFilter_Number($"Filter {propName} 1", propName.FormatCamelCase(), propSetter);
        }

        public static FilterData<T> SimpleFilter_Number(Expression<Func<T, int?>> propSelector, Func<int, T> propSetter)
        {
            if (!(propSelector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{propSelector}' does not refer to a method");
            }

            string propName = me.Member.Name;
            return SimpleFilter_Number($"Filter {propName} 1", propName.FormatCamelCase(), propSetter);
        }
        public static FilterData<T> SimpleFilter_Number(Expression<Func<T, decimal?>> propSelector, Func<decimal, T> propSetter)
        {
            if (!(propSelector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{propSelector}' does not refer to a method");
            }

            string propName = me.Member.Name;
            return SimpleFilter_Number($"Filter {propName} 1", propName.FormatCamelCase(), propSetter);
        }

        public static FilterData<T> SimpleFilter_Number(Expression<Func<T, decimal>> propSelector, Func<decimal, T> propSetter)
        {
            if (!(propSelector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{propSelector}' does not refer to a method");
            }

            string propName = me.Member.Name;
            return SimpleFilter_Number($"Filter {propName} 1", propName.FormatCamelCase(), propSetter);
        }

        public static FilterData<T> SimpleFilter_Number(string testName, string propertyName, Func<int, T> propSetter)
        {
            var match = propSetter(145);
            var noMatch = propSetter(80);
            return new FilterData<T>()
            {
                TestName = testName,
                Filter = new Dictionary<string, List<string>>() { { propertyName.FormatCamelCase(), new List<string>() { 145.ToString() } } },
                Data = new List<T>() { match, noMatch },
                Expected = new List<T>() { match }
            };
        }

        public static FilterData<T> SimpleFilter_Number(string testName, string propertyName, Func<decimal, T> propSetter)
        {
            var match = propSetter(145);
            var noMatch = propSetter(80);
            return new FilterData<T>()
            {
                TestName = testName,
                Filter = new Dictionary<string, List<string>>() { { propertyName.FormatCamelCase(), new List<string>() { 145.ToString() } } },
                Data = new List<T>() { match, noMatch },
                Expected = new List<T>() { match }
            };
        }

        public static FilterData<T> StringEnumFilter(string testName, string propertyName, Func<string, T> propSetter)
        {
            var match = propSetter("the Abc thing");
            var noMatch1 = propSetter("noMatch");
            var noMatch2 = propSetter("the abc thing");
            return new FilterData<T>()
            {
                TestName = testName,
                Filter = new Dictionary<string, List<string>>() { { propertyName.FormatCamelCase(), new List<string>() { "the Abc thing" } } },
                Data = new List<T>() { match, noMatch1, noMatch2 },
                Expected = new List<T>() { match }
            };
        }

        public static IEnumerable<FilterData<T>> SimpleFilter_StringEnum<TEnum>(Expression<Func<T, string>> propSelector, Func<string, T> propSetter)
            where TEnum : Enum
        {
            if (!(propSelector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{propSelector}' does not refer to a method");
            }

            string propName = me.Member.Name;

            return Enum.GetValues(typeof(TEnum)).Cast<TEnum>()
                .Select(x => EnumFilters<TEnum>(propName, x1 => propSetter(x1.ToString()), x, Enum.GetValues(typeof(TEnum)).Cast<TEnum>().ToList()))
                .Aggregate((x1, x2) => x1.Concat(x2));
        }

        public static FilterData<T> SimpleFilter_StringEnum(Expression<Func<T, string>> propSelector, Func<string, T> propSetter)
        {
            if (!(propSelector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{propSelector}' does not refer to a method");
            }

            string propName = me.Member.Name;

            return StringEnumFilter(propName, propName, propSetter);
        }

        public static IEnumerable<FilterData<T>> SimpleFilter_Enum<TEnum>(Expression<Func<T, TEnum?>> propSelector, Func<TEnum, T> propSetter)
            where TEnum : struct, Enum
        {
            if (!(propSelector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{propSelector}' does not refer to a method");
            }

            string propName = me.Member.Name;
            List<TEnum> enums = Enum.GetValues(typeof(TEnum)).OfType<TEnum>().ToList();
            var random = new Random();
            TEnum e = enums.ElementAt(random.Next(0, enums.Count));

            return EnumFilters(propName, propSetter, e, enums);
        }

        public static IEnumerable<FilterData<T>> SimpleFilter_Enum<TEnum>(Expression<Func<T, TEnum>> propSelector, Func<TEnum, T> propSetter)
            where TEnum : Enum
        {
            if (!(propSelector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{propSelector}' does not refer to a method");
            }

            string propName = me.Member.Name;
            List<TEnum> enums = Enum.GetValues(typeof(TEnum)).OfType<TEnum>().ToList();
            var random = new Random();
            TEnum e = enums.ElementAt(random.Next(0, enums.Count));

            return EnumFilters(propName, propSetter, e, enums);

        }

        public static IEnumerable<FilterData<T>> SimleFilter_Date(Expression<Func<T, DateTimeOffset?>> propSelector, Func<DateTimeOffset?, T> propSetter)
        {
            if (!(propSelector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{propSelector}' does not refer to a method");
            }

            string propName = me.Member.Name;
            return DateFilter(propName, propSetter);
        }

        public static IEnumerable<FilterData<T>> SimleFilter_Date(Expression<Func<T, DateTime>> propSelector, Func<DateTime, T> propSetter)
        {
            if (!(propSelector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{propSelector}' does not refer to a method");
            }

            string propName = me.Member.Name;
            return DateFilter(propName, propSetter);
        }
        public static IEnumerable<FilterData<T>> SimleFilter_Date(Expression<Func<T, DateTime?>> propSelector, Func<DateTime?, T> propSetter)
        {
            if (!(propSelector.Body is MemberExpression me))
            {
                throw new ArgumentException($"Expression '{propSelector}' does not refer to a method");
            }

            string propName = me.Member.Name;
            return DateFilter(propName, propSetter);
        }

        // Old Versions
        public static IEnumerable<FilterData<T>> DateFilter(string propertyName, Func<DateTime, T> propSetter)
        {
            var now = DateTime.Now;
            var d1 = propSetter(now);
            var d2 = propSetter(now.AddDays(-2));
            var d3 = propSetter(now.AddDays(2));

            int id = 0;
            yield return new FilterData<T>()
            {
                TestName = $"Filter {propertyName} {++id}",
                Filter = new Dictionary<string, List<string>>() { { propertyName.FormatCamelCase(), new List<string>() { null, SerializeDateTime(now.AddDays(1)) } } },
                Data = new List<T>() { d1, d2, d3 },
                Expected = new List<T>() { d1, d2 }
            };
            yield return new FilterData<T>()
            {
                TestName = $"Filter {propertyName} {++id}",
                Filter = new Dictionary<string, List<string>>() { { propertyName.FormatCamelCase(), new List<string>() { SerializeDateTime(now.AddDays(-1)) } } },
                Data = new List<T>() { d1, d2, d3 },
                Expected = new List<T>() { d1, d3 }
            };
            yield return new FilterData<T>()
            {
                TestName = $"Filter {propertyName} {++id}",
                Filter = new Dictionary<string, List<string>>() { { propertyName.FormatCamelCase(), new List<string>() { SerializeDateTime(now.AddDays(-1)), SerializeDateTime(now.AddDays(1)) } } },
                Data = new List<T>() { d1, d2, d3 },
                Expected = new List<T>() { d1 }
            };
        }

        public static IEnumerable<FilterData<T>> DateFilter(string propertyName, Func<DateTime?, T> propSetter)
        {
            return DateFilter(propertyName, (DateTime x) => propSetter(x));
        }

        public static IEnumerable<FilterData<T>> DateFilter(string propertyName, Func<DateTimeOffset, T> propSetter)
        {
            var now = DateTimeOffset.Now;
            var d1 = propSetter(now);
            var d2 = propSetter(now.AddDays(-2));
            var d3 = propSetter(now.AddDays(2));

            int id = 0;
            yield return new FilterData<T>()
            {
                TestName = $"Filter {propertyName} {++id}",
                Filter = new Dictionary<string, List<string>>() { { propertyName.FormatCamelCase(), new List<string>() { null, SerializeDateTime(now.AddDays(1)) } } },
                Data = new List<T>() { d1, d2, d3 },
                Expected = new List<T>() { d1, d2 }
            };
            yield return new FilterData<T>()
            {
                TestName = $"Filter {propertyName} {++id}",
                Filter = new Dictionary<string, List<string>>() { { propertyName.FormatCamelCase(), new List<string>() { SerializeDateTime(now.AddDays(-1)) } } },
                Data = new List<T>() { d1, d2, d3 },
                Expected = new List<T>() { d1, d3 }
            };
            yield return new FilterData<T>()
            {
                TestName = $"Filter {propertyName} {++id}",
                Filter = new Dictionary<string, List<string>>() { { propertyName.FormatCamelCase(), new List<string>() { SerializeDateTime(now.AddDays(-1)), SerializeDateTime(now.AddDays(1)) } } },
                Data = new List<T>() { d1, d2, d3 },
                Expected = new List<T>() { d1 }
            };
        }

        public static IEnumerable<FilterData<T>> DateFilter(string propertyName, Func<DateTimeOffset?, T> propSetter)
        {
            return DateFilter(propertyName, (DateTimeOffset x) => propSetter(x));
        }

        public static IEnumerable<FilterData<T>> EnumFilter<TEnum>(string testName, string propertyName, Func<TEnum, T> propSetter)
            where TEnum : Enum
        {
            List<TEnum> enums = Enums<TEnum>().ToList();
            return EnumFilters(propertyName, propSetter, enums.ElementAt(new Random().Next(0, enums.Count - 1)), enums);
        }

        private static IEnumerable<FilterData<T>> EnumFilters<TEnum>(string propName, Func<TEnum, T> propSetter, TEnum @enum, List<TEnum> enums)
        {
            string propNameCamel = propName.FormatCamelCase();
            var excepts = enums.Except(new TEnum[] { @enum }).ToList();

            yield return new FilterData<T>()
            {
                TestName = $"Filter {propName} 1",
                Filter = new Dictionary<string, List<string>>() { { propNameCamel, new List<string>() } },
                Data = new List<T>() { propSetter(@enum) },
                Expected = new List<T>() { propSetter(@enum) },
            };

            yield return new FilterData<T>()
            {
                TestName = $"Filter {propName} 2",
                Filter = new Dictionary<string, List<string>>() { { propNameCamel, enums.Select(x => x.ToString()).ToList() } },
                Data = new List<T>() { propSetter(@enum) },
                Expected = new List<T>() { propSetter(@enum) },
            };

            yield return new FilterData<T>()
            {
                TestName = $"Filter {propName} 3",
                Filter = new Dictionary<string, List<string>>() { { propNameCamel, enums.Select(x => x.ToString()).ToList() } },
                Data = enums.Select(propSetter).ToList(),
                Expected = enums.Select(propSetter).ToList(),
            };

            yield return new FilterData<T>()
            {
                TestName = $"Filter {propName} 4",
                Filter = new Dictionary<string, List<string>>() { { propNameCamel, new List<string>() { @enum.ToString() } } },
                Data = new List<T>() { propSetter(@enum) },
                Expected = new List<T>() { propSetter(@enum) },
            };

            yield return new FilterData<T>()
            {
                TestName = $"Filter {propName} 5",
                Filter = new Dictionary<string, List<string>>() { { propNameCamel, new List<string>() { @enum.ToString() } } },
                Data = enums.Select(propSetter).ToList(),
                Expected = new List<T>() { propSetter(@enum) },
            };

            yield return new FilterData<T>()
            {
                TestName = $"Filter {propName} 6",
                Filter = new Dictionary<string, List<string>>() { { propNameCamel, excepts.Select(x => x.ToString()).ToList() } },
                Data = new List<T>() { propSetter(@enum) },
                Expected = new List<T>(),
            };

            yield return new FilterData<T>()
            {
                TestName = $"Filter {propName} 7",
                Filter = new Dictionary<string, List<string>>() { { propNameCamel, excepts.Select(x => x.ToString()).ToList() } },
                Data = enums.Select(propSetter).ToList(),
                Expected = excepts.Select(propSetter).ToList(),
            };

        }

        // Helper Methods
        private static string SerializeDateTime(DateTime dateTime)
        {
            return JsonConvert.DeserializeObject<string>(JsonConvert.SerializeObject(dateTime));
        }

        private static string SerializeDateTime(DateTimeOffset dateTime)
        {
            return JsonConvert.DeserializeObject<string>(JsonConvert.SerializeObject(dateTime));
        }

        internal static IEnumerable<T> Enums<T>() where T : Enum
        {
            return Enum.GetValues(typeof(T)).OfType<T>();
        }
    }
}
