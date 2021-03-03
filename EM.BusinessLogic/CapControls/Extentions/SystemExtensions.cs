
using System;
using System.Linq;
using System.Collections.Generic;
using System.Xml.Linq;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace System
{
	public static class SystemExtensions
    {
        /// <summary>
        /// Returns "true" if not null and .Value is "true"
        /// </summary>
        /// <param name="value">Value to Test</param>
        /// <returns>true or false</returns>
        [Transaction]
        public static bool IsTrue(this bool? value)
        {
            return value.HasValue && value.Value;
        }
        /// <summary>
        /// Returns "true" if not null and .Value is "false"
        /// </summary>
        /// <param name="value">Value to Test</param>
        /// <returns>true or false</returns>
        [Transaction]
        public static bool IsFalse(this bool? value)
        {
            return value.HasValue && !value.Value;
        }

        /// <summary>
        /// Returns null Guid if IssueId >= 2000000000
        /// </summary>
        /// <param name="value">Guid</param>
        /// <param name="issueId">Issue ID</param>
        [Transaction]
        public static Guid? ToTestGuid(this Guid value, int? issueId)
        {
            return (issueId.HasValue && issueId.Value >= 2000000000) ? null : (Guid?)value;
        }

        /// <summary>
        /// Returns null Guid if IssueId >= 2000000000
        /// </summary>
        /// <param name="value">Guid</param>
        /// <param name="issueId">Issue ID</param>
        [Transaction]
        public static Guid? ToTestGuid(this Guid value, string issueId)
        {
            var numbersOnly = new string(issueId.Where(c => char.IsDigit(c)).ToArray());

            return (!string.IsNullOrEmpty(numbersOnly) && numbersOnly.ToInt() >= 2000000000) ? null : (Guid?)value;
        }

        /// <summary>
        /// SQL Server IN operator equivalent
        /// </summary>
        [Transaction]
        public static bool In<T>(this T value, params T[] values)
        {
            return value.In(default(IEqualityComparer<T>), values);
        }
        /// <summary>
        /// SQL Server IN operator equivalent
        /// </summary>
        [Transaction]
        public static bool In<T>(this T value, IEqualityComparer<T> comparer, params T[] items)
        {
            return items.Contains(value, comparer);
        }

        /// <summary>
        /// AddDays extension for nullable DateTime.
        /// Returns null if source DateTime or days value is null.
        /// </summary>
        /// <returns>Null if source DateTime is null</returns>
        [Transaction]
        public static DateTime? AddDays(this DateTime? value, double? days)
        {
            if (value == null || days == null)
                return null;
            return value.Value.AddDays(days.Value);
        }
        /// <summary>
        /// AddMonths extension for nullable DateTime.
        /// Returns null if source DateTime or months value is null.
        /// </summary>
        /// <returns>Null if source DateTime is null</returns>
        [Transaction]
        public static DateTime? AddMonths(this DateTime? value, int? months)
        {
            if (value == null || months == null)
                return null;
            return value.Value.AddMonths(months.Value);
        }
        //	/// <summary>
        //	/// Creates a tab-delimited string of the IEnumerable's items
        //	/// </summary>
        //	/// <typeparam name="T">Type of items in enumerable</typeparam>
        //	public static string Flatten<T>(this IEnumerable<T> value)
        //	{
        //		return string.Join("\t", value);
        //	}
        //	/// <summary>
        //	/// Creates a tab-delimited string of the IDictionary's items as key=value
        //	/// </summary>
        //	/// <typeparam name="TKey">Type of Key</typeparam>
        //	/// <typeparam name="TValue">Type of Value</typeparam>
        //	public static string Flatten<TKey, TValue>(this IDictionary<TKey, TValue> value)
        //	{
        //		return string.Join("\t", value.Select(kv => kv.Key.ToString() + '=' + kv.Value.ToString()));
        //	}
        //	/// <summary>
        //	/// Creates a CrLf-delimited string of IEnumerables items
        //	/// </summary>
        //	/// <typeparam name="T">Type of items in IEnumerable</typeparam>
        //	public static string ToText<T>(this IEnumerable<T> value)
        //	{
        //		return string.Join("\r\n", value);
        //	}
        //	/// <summary>
        //	/// Creates a CrLf-delimited string of IEnumerables items
        //	/// </summary>
        //	/// <typeparam name="T">Type of items in IEnumerable</typeparam>
        //	public static string ToText<TKey, TValue>(this IDictionary<TKey, TValue> value)
        //	{
        //		return string.Join("\r\n", value.Select(kv => kv.Key.ToString() + '=' + kv.Value.ToString()));
        //	}

        //	/// <summary>
        //	/// Repeats the string n times (by times parameter)
        //	/// </summary>
        //	/// <param name="value">this string</param>
        //	/// <param name="times"># of times to repeat</param>
        //	public static string Repeat(this string value, int times)
        //	{
        //		if (times < 1)
        //			return "";
        //		return string.Concat(Enumerable.Repeat(value, times));
        //	}

        //	/// <summary>
        //	/// <para>Returns an XML string representing the objects with no namespaces or &lt;?xml /&gt; tag</para>
        //	/// <para>Useful for sending to the database or via HTTP</para>
        //	/// </summary>
        //	/// <typeparam name="T">type of object to serialize</typeparam>
        //	/// <param name="items"></param>
        //	/// <param name="rootName"><para>If not null, rootName will be the root element name</para><para>null will use the system default.</para></param>
        //	/// <param name="flat">true for unformatted XML</param>
        //	public static string ToXml<T>(this IEnumerable<T> items, string rootName, bool flat = true) where T : class
        //	{
        //		var options = flat ? SaveOptions.DisableFormatting : SaveOptions.None;
        //		var serializer = rootName != null
        //			? new XmlSerializer(typeof(List<T>), new XmlRootAttribute(rootName))
        //			: new XmlSerializer(typeof(List<T>));

        //		using (var stream = new StringWriter())
        //		{
        //			//	Create string with no namespaces
        //			serializer.Serialize(stream, items.ToList(), new XmlSerializerNamespaces(new XmlQualifiedName[] { new XmlQualifiedName("") }));
        //			//	Reparse with XDocument to remove <?xml/> tag
        //			return XDocument.Parse(stream.ToString()).ToString(options);
        //		}
        //	}
        //	/// <summary>
        //	/// <para>Returns an XML string representing the object with no namespaces or &lt;?xml /&gt; tag</para>
        //	/// <para>Useful for sending to the database or via HTTP</para>
        //	/// </summary>
        //	/// <typeparam name="T">type of object to serialize</typeparam>
        //	/// <param name="value"></param>
        //	/// <param name="flat">true for unformatted XML</param>
        //	public static string ToXml<T>(this T value, bool flat = true) where T : class
        //	{
        //		var options = flat ? SaveOptions.DisableFormatting : SaveOptions.None;
        //		var serializer = new XmlSerializer(typeof(T));

        //		using (var stream = new StringWriter())
        //		{
        //			//	Create string with no namespaces
        //			serializer.Serialize(stream, value, new XmlSerializerNamespaces(new XmlQualifiedName[] { new XmlQualifiedName("") }));
        //			//	Reparse with XDocument to remove <?xml/> tag
        //			return XDocument.Parse(stream.ToString()).ToString(options);
        //		}
        //	}

        //	/// <summary>
        //	/// Deserializes XML string to the specified object
        //	/// </summary>
        //	/// <typeparam name="T">type of object</typeparam>
        //	/// <param name="xml"></param>
        //	/// <param name="rootName">root element name</param>
        //	public static T FromXml<T>(this string xml, string rootName = null)
        //	{
        //		using (var reader = new StringReader(xml))
        //		{
        //			var deserializer = rootName != null
        //				? new XmlSerializer(typeof(T), new XmlRootAttribute(rootName))
        //				: new XmlSerializer(typeof(T));
        //			return (T)deserializer.Deserialize(reader);
        //		}
        //	}

        //	public static string RandomString(this Random value, int length)
        //	{
        //		if (value == null || length < 0)
        //			return null;
        //		if (length == 0)
        //			return string.Empty;

        //		char[] chars = new char[length];
        //		byte val;
        //		for (int i = 0; i < length; i++)
        //		{
        //			//  A-Z (Z+1 actually)
        //			val = (byte)value.Next(65, 91);
        //			//  Every so often, make one lower-case
        //			if (value.Next(2) == 1)
        //				val += 32;
        //			chars[i] = (char)val;
        //		}
        //		return new string(chars);
        //	}

        //	public static string RandomDigits(this Random value, int length)
        //	{
        //		if (value == null || length < 0)
        //			return null;
        //		if (length == 0)
        //			return string.Empty;

        //		char[] chars = new char[length];
        //		for (int i = 0; i < length; i++)
        //		{
        //			//  0-9 (9+1 actually)
        //			chars[i] = (char)(byte)value.Next(48, 58);
        //		}
        //		return new string(chars);
        //	}
        //	/// <summary>
        //	/// Searches for the specified substring and returns the zero-based index of the first occurrence
        //	/// within the entire source string using the specified CurrentCulture value ignoring case and diacritics.
        //	/// </summary>
        //	/// <param name="search">The string to locate</param>
        //	/// <returns>The zero-based index of the first occurrence of value within the entire source if found; otherwise, -1.</returns>
        //	public static int IgnoreDiacriticsIndexOf(this string value, string search)
        //	{
        //		//  If both are null, return 0 (match). If only one is null return -1 (non-match)
        //		if (value == null || search == null)
        //			return value == search ? 0 : -1;
        //		return CultureInfo.CurrentCulture.CompareInfo.IndexOf(value, search, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace);
        //	}
        //	/// <summary>
        //	/// Searches for the specified substring and returns true if found using the specified CurrentCulture value ignoring case and diacritics.
        //	/// </summary>
        //	/// <param name="search">The string to locate</param>
        //	/// <returns>true if found; otherwise, false.</returns>
        //	public static bool IgnoreDiacriticsContains(this string value, string search) => value.IgnoreDiacriticsIndexOf(search) >= 0;
        //	/// <summary>
        //	/// Returns true if the strings match, ignoring case and diacritics.
        //	/// </summary>
        //	/// <param name="other">The string to compare</param>
        //	/// <returns>true if strings match; otherwise, false.</returns>
        //	public static bool IgnoreDiacriticsEquals(this string value, string other)
        //	{
        //		//  If both are null, return true. If only one is null return false
        //		if (value == null || other == null)
        //			return value == other;
        //		return CultureInfo.CurrentCulture.CompareInfo.Compare(value, other, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) == 0;
        //	}
        //	/// <summary>
        //	/// Compares two strings using the CurrentCulture, ignoring case and diacritics.
        //	/// </summary>
        //	/// <param name="other">The string to compare</param>
        //	/// <returns>
        //	/// 0: The two strings are equal.
        //	/// -1: "this" is less than "other".
        //	/// 1: "this" is greater than "other".
        //	/// </returns>
        //	public static int IgnoreDiacriticsCompare(this string value, string other)
        //	{
        //		//  If both are null, return 0. If "this" is null, return "less than", otherwise "greater than"
        //		if (value == null || other == null)
        //			return value == other ? 0 : value == null ? -1 : 1;
        //		return CultureInfo.CurrentCulture.CompareInfo.Compare(value, other, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace);
        //	}
        //	public static int? TryParseInt(this string value)
        //	{
        //		int test;
        //		return int.TryParse(value, out test) ? test : (int?)null;
        //	}

    }

}

