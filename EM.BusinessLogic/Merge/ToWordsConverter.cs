using Humanizer;
using System;
using System.Globalization;

namespace EM.BusinessLogic.Merge
{
    internal class ToWordsConverter
    {
        public string Convert(DateTime date)
        {
            var day = date.Day.ToOrdinalWords();
            var month = date.ToString("MMMM", CultureInfo.InvariantCulture);
            var year = date.Year.ToWords();

            var result = $"{day} of {month} {year}";

            return result;
        }

        public string Convert(int number)
        {
            return number.ToWords(CultureInfo.InvariantCulture);
        }

        public string Convert(decimal number)
        {
            int whole = (int)number;
            string wholeWords = whole.ToWords(CultureInfo.InvariantCulture);

            int count = BitConverter.GetBytes(decimal.GetBits(number)[3])[2];

            if (count == 0)
            {
                return wholeWords;
            }

            int pow = (int)Math.Pow(10, count);
            int fraction = (int)(number % 1.0m * pow);

            string fractionWords = fraction.ToWords(CultureInfo.InvariantCulture);
            string ordinalWords = pow.ToOrdinalWords(CultureInfo.InvariantCulture);

            return $"{wholeWords} and {fractionWords} {ordinalWords}";
        }
    }
}
