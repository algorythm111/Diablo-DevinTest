using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

using NewRelic.Api.Agent;

namespace EM.Utilities.Extensions
{
    public static class ComparisonExtensions
    {
        /// <summary>
        /// Checks to see if a value for a type is it's default value.
        /// </summary>
        /// <typeparam name="T">Any type</typeparam>
        /// <param name="value">The value you want to inspect to see if it's default</param>
        /// <returns>True if default value</returns>
        [Transaction]
        public static bool IsDefaultValue<T>(this T value)
        {
            return EqualityComparer<T>.Default.Equals(value, default(T));
        }


        /// <summary>
        /// Uses reflection to compare public properties of 2 identical classes for equality. 
        /// </summary>
        /// <remarks>
        /// This uses reflection and therefore should be used cautiously due to performance impact.
        /// </remarks>
        /// <typeparam name="T">Class</typeparam>
        /// <param name="self">Source class</param>
        /// <param name="to">Comparison class</param>
        /// <param name="ignore">Properties to ignore</param>
        /// <returns>True if ALL public instance members are equal</returns>
        [Transaction]
        public static bool PublicInstancePropertiesEqual<T>(this T self, T to, params string[] ignore) where T : class
        {
            if (self != null && to != null)
            {
                var type = typeof(T);
                var ignoreList = new List<string>(ignore);
                var unequalProperties =
                    from pi in type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                    where !ignoreList.Contains(pi.Name)
                    let selfValue = type.GetProperty(pi.Name).GetValue(self, null)
                    let toValue = type.GetProperty(pi.Name).GetValue(to, null)
                    where selfValue != toValue && (selfValue == null || !selfValue.Equals(toValue))
                    select selfValue;
                return !unequalProperties.Any();
            }
            return self == to;
        }

        [Transaction]
        public static bool Compare<T1, T2>(this Tuple<T1, T2> value, T1 tupleVal1, T2 tupleVal2)
        {
            return value.Item1.Equals(tupleVal1) && value.Item2.Equals(tupleVal2);
        }
    }
}
