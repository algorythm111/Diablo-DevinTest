using EM.BusinessLogic.Companies.Enums;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace EM.BusinessLogic.Merge.Tags
{
    public abstract class MergeTag
    {
        public virtual bool Indexed { get; } = false;

        protected MergeContext Context { get; private set; }
        protected TagValue OverrideValue { get; set; }

        private readonly List<string> keys = new List<string>();

        public MergeTag(MergeContext mergeContext, params string[] keys)
        {
            this.Context = mergeContext;

            this.keys.AddRange(keys);
            if (!this.keys.Any())
            {
                this.keys.Add(GetKeyFromClassName());
            }
        }

        /// <summary>
        /// Resolves tag value.
        /// </summary>
        /// <param name="parameters"></param>
        /// <returns></returns>
        /// <exception cref="MissingContextException"></exception>
        /// <exception cref="MissingEntityException"></exception>
        public abstract TagValue Resolve(params string[] parameters);

        public bool MatchesKey(string key)
        {
            return keys.Contains(key, StringComparer.OrdinalIgnoreCase);
        }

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

        private string GetKeyFromClassName()
        {
            const string suffix = "Tag";
            var key = GetType().Name;
            if (key.EndsWith(suffix))
            {
                key = key.Substring(0, key.Length - suffix.Length);
            }
            return key;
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
