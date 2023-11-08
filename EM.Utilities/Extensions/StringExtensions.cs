using System;
using System.Globalization;
using System.Linq;
using System.Text;
using NewRelic.Api.Agent;

namespace EM.Utilities.Extensions
{
    public static class StringExtensions
    {
        [Transaction]
        public static string Base64Encode(this string plaintext)
        {
            var plaintextBytes = Encoding.UTF8.GetBytes(plaintext);
            return Convert.ToBase64String(plaintextBytes);
        }

        [Transaction]
        public static string Base64Decode(this string base64encodedData)
        {
            var base64bytes = Convert.FromBase64String(base64encodedData);
            return Encoding.UTF8.GetString(base64bytes);
        }

        [Transaction]
        public static string TrimIfNotNull(this string value)
        {
            return value != null ? value.Trim() : "";
        }

        [Transaction]
        public static decimal ToDecimal(this string str)
        {
            if (string.IsNullOrEmpty(str))
                return 0;

            decimal d;

            return !decimal.TryParse(str, out d) ? 0 : d;
        }

        [Transaction]
        public static bool IsNumeric(this string str, NumberStyles style = NumberStyles.Number, CultureInfo culture = null)
        {
            double num;
            if (culture == null) culture = CultureInfo.InvariantCulture;
            return Double.TryParse(str, style, culture, out num) && !String.IsNullOrWhiteSpace(str);

        }

        [Transaction]
        public static string Truncate(this string str, int length, string ellipsis = "")
        {
            if (string.IsNullOrEmpty(str) || str.Length <= length) return str;
            return $"{str.Substring(0, length - ellipsis.Length)}{ellipsis}";
        }

        [Transaction]
        public static string ToTitleCase(this string str)
        {
            if (string.IsNullOrEmpty(str)) return str;
            return $"{str.Substring(0, 1).ToUpper()}{str.Substring(1, str.Length - 1).ToLower()}";
        }

        [Transaction]
        public static string ToReportCodeCase(this string str)
        {
            if (string.IsNullOrEmpty(str)) return str;
            var strAry = str.Split('_');
            var newStr = "";
            foreach (var word in strAry)
            {
                newStr += ToTitleCase(word) + "_";
            }
            return newStr.TrimEnd('_');
        }

        [Transaction]
        public static string FormatAsCurrency(this string str, int precision, string currencySymbol)
        {
            str = FormatAsDecimal(str, precision);
            var stringAsDecimal = Decimal.Parse(str);
            return stringAsDecimal.ToString("C" + precision).Replace("$", currencySymbol);
        }

        [Transaction]
        public static string FormatAsDecimal(this string str, int precision)
        {
            var stringAsDecimal = Decimal.Parse(str);
            var format = "#,##0.";
            for (var i = 0; i < precision; i++)
            {
                format += "0";
            }
            return stringAsDecimal.ToString(format);
        }

        [Transaction]
        public static string FormatAsDate(this string str, int precision)
        {
            // what should precision do? It can be 0 or 2.
            var stringAsDate = Convert.ToDateTime(str);
            //var pr = "d";
            //var outStr = stringAsDate.ToString(pr);
            var outStr = $"{stringAsDate:d}";
            return outStr;
        }

        [Transaction]
        public static string FormatAsSSN(this string str)
        {
            if (str.Length <= 3)
                return str;
            if (str.Length > 3 && str.Length <= 5)
                return str.Insert(3, "-");

            return str.Insert(5, "-").Insert(3, "-");

        }

        [Transaction]
        public static string FormatCamelCase(this string str, bool upperFirst = false)
        {
            if (string.IsNullOrEmpty(str))
            {
                return str;
            }

            if (str.Skip(1).Any())
            {
                return $"{(upperFirst ? str.Substring(0, 1).ToUpper() : str.Substring(0, 1).ToLower())}{str.Substring(1, str.Length - 1)}";
            }
            else
            {
                return str.ToLower();
            }
        }

        [Transaction]
        public static string TrimDecimals(string str, int precision)
        {
            #region string manual manipulation
            if (str.Contains("."))
            {
                if ((str.Length - str.IndexOf(".")) > precision)
                    return str.Substring(0, str.IndexOf(".") + precision + 1);

                for (var x = 0; x <= precision - (str.Length - str.IndexOf(".") - 1); x++)
                {
                    str += "0";
                }
                return str;
            }

            str += ".";
            for (var x = 0; x <= precision; x++)
            {
                str += "0";
            }
            return str;
            #endregion
        }

        /// <summary>
        /// Returns a string formatted as Currency, Decimal, Date or SSN 
        /// </summary>
        /// <param name="value"></param>
        /// <param name="dataInfo"></param>
        /// <param name="currencySign"></param>
        /// <returns></returns>
        [Transaction]
        public static string GetFormattedValue(this string value, string dataInfo, string currencySign = "$")
        {
            var type = dataInfo.Substring(0, 3);
            var precision = dataInfo.Length > 3 ? dataInfo.Substring(3, 1).ToInt() : 0;
            var returnStr = "";
            switch (type)
            {
                case "cur":
                    returnStr = value.FormatAsCurrency(precision, currencySign);
                    break;
                case "dec":
                    returnStr = value.FormatAsDecimal(precision);
                    break;
                case "dat":
                case "date":
                    returnStr = value.FormatAsDate(precision);
                    break;
                case "SSN":
                    returnStr = value.FormatAsSSN();
                    break;
                default:
                    return value;
            }
            return returnStr;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        [Transaction]
        public static string ConvertNullOrEmptyTo(this string @this, string @default)
        {
            return (@this == null || @this.Trim().Length == 0) ? @default : @this;
        }

        [Transaction]
        public static string NullIfEmpty(this string inStr)
        {
            return string.IsNullOrWhiteSpace(inStr) ? null : inStr;
        }

        /// <summary>
        /// Converts the specified string to a boolean value.
        /// </summary>
        /// <param name="value">A <see cref="string"/> to be converted.</param>
        /// <returns><c>true</c> or <c>false</c> depending on the <paramref name="value"/> specified.</returns>
        /// <exception cref="ArgumentException"><paramref name="value"/> is <c>null</c> or an empty <see cref="string"/>.
        /// <para>or</para>
        /// <paramref name="value"/> could otherwise not be converted to a <see cref="bool"/> value.</exception>
        /// <remarks>Will convert a single character string of 'y' to <c>true</c> and 'n' to <c>false</c>.
        /// Otherwise, this method uses the <see cref="bool.TryParse"/> method.</remarks>
        [Transaction]
        public static bool ToBoolean(this string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Unable to convert a null or empty string to a boolean value",
                    nameof(value));
            }
            if (value.Trim().Equals("y", StringComparison.InvariantCultureIgnoreCase))
            {
                return true;
            }
            if (value.Trim().Equals("n", StringComparison.InvariantCultureIgnoreCase))
            {
                return false;
            }
            bool result;
            if (bool.TryParse(value, out result))
            {
                return result;
            }
            throw new ArgumentException($"Unable to convert '{value}' to a boolean value",
                nameof(value));
        }

        [Transaction]
        public static bool? ToNullableBoolean(this string value)
        {
            switch (value)
            {
                case "Y":
                case "y":
                    return true;
                case "N":
                case "n":
                    return false;
                default:
                    return null;
            }
        }

        [Transaction]
        public static string TakeLetters(this string value)
        {
            return value.TakeWhere(x => char.IsLetter(x));
        }

        [Transaction]
        public static string WithoutLetters(this string value)
        {
            return value.TakeWhere(x => !char.IsLetter(x));
        }

        [Transaction]
        public static string TakeWhere(this string value, Func<char, bool> predicate)
        {
            if (string.IsNullOrEmpty(value)) return value;
            return new string(value.Where(predicate).ToArray());
        }
    }
}