using EM.BusinessLogic.Companies.Enums;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace EM.BusinessLogic.Merge.Tags
{
    public abstract class MergeTag
    {
        internal string OverrideValue { get; set; }

        protected MergeContext Context { get; private set; }

        public List<string> Keys { get; private set; } = new List<string>();

        public MergeTag(MergeContext mergeContext, params string[] keys)
        {
            this.Context = mergeContext;

            Keys.AddRange(keys);

            if (!Keys.Any())
            {
                var key = this.GetType().Name;

                if (key.EndsWith("Tag"))
                {
                    key = key.Substring(0, key.Length - 3);
                }

                Keys.Add(key);
            }
        }

        public virtual TagClass TagClass { get; } = TagClass.Miscellaneous;

        public virtual bool Indexed { get; } = false;

        public virtual IEnumerable<int> Indexes { get; } = Enumerable.Empty<int>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parameters"></param>
        /// <returns></returns>
        /// <exception cref="MissingContextException"></exception>
        /// <exception cref="MissingEntityException"></exception>
        public string Resolve(params string[] parameters)
        {
            if (OverrideValue != null)
            {
                return OverrideValue;
            }

            return GetValue(parameters);
        }

        public bool MatchesKey(string key)
        {
            return Keys.Contains(key, StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>
        /// </summary>
        /// <param name="parameters"></param>
        /// <returns></returns>
        /// <exception cref="MissingContextException"></exception>
        /// <exception cref="MissingEntityException"></exception>
        protected abstract string GetValue(params string[] parameters);

        protected string Format(DateTime? dateTime)
        {
            if (dateTime.HasValue)
            {
                return Format(dateTime.Value);
            }

            return null;
        }

        protected string Format(DateTime dateTime)
        {
            var dateFormat = Context.Company.Value?.DateFormat;
            var format = GetDateFormat(dateFormat);

            return dateTime.ToString(format, CultureInfo.InvariantCulture);
        }

        protected string FormatCurrency(decimal value)
        {
            var currencySymbol = Context.CurrencySymbol.Value;
            int decimalCount = BitConverter.GetBytes(decimal.GetBits(value)[3])[2];
            decimalCount = Math.Max(decimalCount, 2); // minimum 2 decimals (cents)
            var result = $"{currencySymbol}{value.ToString("N" + decimalCount)}";

            return result;
        }

        protected string FormatNumber(decimal number)
        {
            int decimalCount = BitConverter.GetBytes(decimal.GetBits(number)[3])[2];
            return number.ToString("N" + decimalCount);
        }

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
