using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Xml.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using NewRelic.Api.Agent;

namespace EM.Utilities.Extensions
{
    public static class ConversionExtensions
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="source"></param>
        /// <returns></returns>
        [Transaction]
        public static decimal ToDecimal(this object source)
        {
            decimal output = 0;
            if (source != null)
            {
                decimal.TryParse(source.ToString(), out output);
            }
            return output;
        }

        [Transaction]
        public static long ToLong(this object source)
        {
            long output = 0;
            if (source != null)
            {
                long.TryParse(source.ToString(), out output);
            }
            return output;
        }

        [Transaction]
        public static double ToDouble(this object source)
        {
            double output = 0;
            if (source != null)
            {
                double.TryParse(source.ToString(), out output);
            }
            return output;
        }

        [Transaction]
        public static int ToInt(this object source)
        {
            int output = 0;
            if (source != null)
            {
                int.TryParse(source.ToString(), out output);
            }
            return output;
        }

        [Transaction]
        public static Int64 ToInt64(this object source)
        {
            Int64 output = 0;
            if (source != null)
            {
                Int64.TryParse(source.ToString(), out output);
            }
            return output;
        }

        [Transaction]
        public static DateTime ToDateTime(this object source)
        {
            DateTime output = new DateTime();
            if (source != null)
            {
                DateTime.TryParse(source.ToString(), out output);
            }
            return output;
        }

        [Transaction]
        public static DateTimeOffset ToDateTimeOffset(this object source)
        {
            DateTimeOffset output = new DateTimeOffset();
            if (source != null)
            {
                DateTimeOffset.TryParse(source.ToString(), out output);
            }
            return output;
        }

        [Transaction]
        public static bool ToBool(this object source)
        {
            bool output = false;
            if (source != null)
            {
                bool.TryParse(source.ToString(), out output);
            }
            return output;
        }

        [Transaction]
        public static Int64 ToUnixEpochTimeSeconds(this DateTime source)
        {
            TimeSpan unixTime = source.ToUniversalTime() - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            return Convert.ToInt64(unixTime.TotalSeconds);
        }

        [Transaction]
        public static Int64 ToUnixEpochTimeMilliSeconds(this DateTime source)
        {
            var truncatedSource = source.AddTicks(-(source.Ticks % TimeSpan.TicksPerSecond));
            var unixTime = truncatedSource.ToUniversalTime().Subtract(new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc));
            return unixTime.TotalMilliseconds.ToInt64();
        }

        [Transaction]
        public static NameValueCollection ToNameValueCollection<TKey, TValue>(this IDictionary<TKey, TValue> dict)
        {
            var nameValueCollection = new NameValueCollection();

            foreach (var kvp in dict)
            {
                if (kvp.Value == null) continue;
                string value = kvp.Value.ToString();
                nameValueCollection.Add(kvp.Key.ToString(), value);
            }

            return nameValueCollection;
        }

        /// <summary>
        /// Receives key an value pair for building the Dictionary, but also receives a lambda function as a predicate to filter for nulls
        /// </summary>
        /// <typeparam name="TSource"></typeparam>
        /// <typeparam name="TKey"></typeparam>
        /// <typeparam name="TValue"></typeparam>
        /// <param name="source"></param>
        /// <param name="keySelector"></param>
        /// <param name="elementSelector"></param>
        /// <param name="predicate"></param>
        /// <returns></returns>
        [Transaction]
        public static Dictionary<TKey, TValue> ToSafeDictionary<TSource, TKey, TValue>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TValue> elementSelector, Func<TSource, bool>  predicate )
        {
            Dictionary<TKey, TValue> dict = new Dictionary<TKey, TValue>();
            
            foreach (TSource item in source.Where(predicate))
            {
                if (keySelector(item) != null && elementSelector(item) != null && !dict.ContainsKey(keySelector(item)))
                {
                    dict.Add(keySelector(item), elementSelector(item));
                }
            }

            return dict;
            //x => x.Key != null && x.Value != null
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="input"></param>
        /// <returns></returns>
        [Transaction]
        public static string ToXml<T>(this T input)
        {
            if (input == null) return null;

            using (var sw = new StringWriter())
            {
                var serializer = new XmlSerializer(typeof(T));
                serializer.Serialize(sw, input);
                return sw.ToString();
            }
        }

        [Transaction]
        public static string ToJsonString<T>(this T input)
        {
            return JsonConvert.SerializeObject(input);
        }

        [Transaction]
        public static string ToCamelCaseJsonString<T>(this T input)
        {
            var jsonSettings = new JsonSerializerSettings { ContractResolver = new CamelCasePropertyNamesContractResolver() };
            return JsonConvert.SerializeObject(input, jsonSettings);
        }

        [Transaction]
        public static T FromJson<T>(this string input)
        {
            return JsonConvert.DeserializeObject<T>(input);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="input"></param>
        /// <returns></returns>
        [Transaction]
        public static T FromXml<T>(this string input)
        {
            if (string.IsNullOrEmpty(input)) return  default(T);
            using (var sr = new StreamReader(input))
            {
                var serializer = new XmlSerializer(typeof(T));
                return (T)serializer.Deserialize(sr);
            }
        }

        [Transaction]
        public static string ToDateString(this decimal date)
        {
            var intVal = date.ToInt();
            var intDay = intVal % 100;
            var intMonth = intVal / 100;
            return intMonth.ToString("00") + "/" + intDay.ToString("00");
        }

        [Transaction]
        public static decimal ToDateDecimal(this string date)
        {
            return date.Replace("/", "").ToDecimal();
        }
    }
}
