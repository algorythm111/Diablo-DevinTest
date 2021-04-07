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
            // TODO spell decimal places
            return ((int)number).ToWords(CultureInfo.InvariantCulture);
        }
    }
}
