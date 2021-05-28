using EM.BusinessLogic.Companies.Enums;
using Humanizer;
using NewRelic.Api.Agent;
using System;
using System.Globalization;

namespace EM.BusinessLogic.Merge
{
    public static class Formatters
    {
        private static readonly CultureInfo cultureInfo = CultureInfo.InvariantCulture;

        [Transaction]
        public static string ConvertToWords(DateTime date)
        {
            var day = date.Day.ToOrdinalWords();
            var month = date.ToString("MMMM", cultureInfo);
            var year = date.Year.ToWords();

            var result = $"{day} of {month} {year}";

            return result;
        }

        [Transaction]
        public static string ConvertToWords(int number)
        {
            return number.ToWords(cultureInfo);
        }

        [Transaction]
        public static string ConvertToWords(decimal number)
        {
            int whole = (int)number;
            string wholeWords = whole.ToWords(cultureInfo);

            int count = BitConverter.GetBytes(decimal.GetBits(number)[3])[2];

            if (count == 0)
            {
                return wholeWords;
            }

            int pow = (int)Math.Pow(10, count);
            int fraction = (int)(number % 1.0m * pow);

            string fractionWords = fraction.ToWords(cultureInfo);
            string ordinalWords = pow.ToOrdinalWords(cultureInfo);

            return $"{wholeWords} and {fractionWords} {ordinalWords}";
        }

        [Transaction]
        public static string FormatNumber(decimal number)
        {
            int decimalCount = BitConverter.GetBytes(decimal.GetBits(number)[3])[2];
            return number.ToString("N" + decimalCount);
        }

        [Transaction]
        public static string FormatCurrency(decimal value, string currencySymbol)
        {
            int decimalCount = BitConverter.GetBytes(decimal.GetBits(value)[3])[2];
            decimalCount = Math.Max(decimalCount, 2); // minimum 2 decimals (cents)
            var result = $"{currencySymbol}{value.ToString("N" + decimalCount)}";

            return result;
        }

        [Transaction]
        public static string FormatDate(DateTime dateTime, DateFormatEnum? dateFormat)
        {
            var format = GetDateFormat(dateFormat);
            return dateTime.ToString(format, cultureInfo);
        }

        [Trace]
        private static string GetDateFormat(DateFormatEnum? dateFormat)
        {
            switch (dateFormat)
            {
                case null:
                case DateFormatEnum.Mmddyyyy: return "MM/dd/yyyy";
                case DateFormatEnum.Ddmmyyyy: return "dd/MM/yyyy";
            }

            throw new ArgumentException("Cannot translate " + dateFormat + " to a DateFormat string");
        }
    }
}
