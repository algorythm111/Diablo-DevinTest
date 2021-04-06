using EM.BusinessLogic.Companies.Enums;
using Humanizer;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.BusinessLogic.Merge.Tags
{
    public abstract class MergeTag
    {
        internal string OverrideValue { get; set; }

        protected MergeContext Context { get; private set; }

        private List<string> Keys { get; } = new List<string>();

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

        public bool MatchesKey(string key)
        {
            return Keys.Contains(key, StringComparer.OrdinalIgnoreCase);
        }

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

        /// <summary>
        /// </summary>
        /// <param name="parameters"></param>
        /// <returns></returns>
        /// <exception cref="MissingContextException"></exception>
        /// <exception cref="MissingEntityException"></exception>
        protected abstract string GetValue(params string[] parameters);

        public virtual bool Indexed { get; } = false;

        protected string Words(int v)
        {
            return v.ToWords();
        }

        protected string Words(decimal v)
        {
            return ((int)v).ToWords();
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
            var dateFormat = Context.Company.Value.DateFormat;
            var format = TranslateDateFormat(dateFormat);

            return dateTime.ToString(format);
        }

        private static string TranslateDateFormat(DateFormatEnum dateFormat)
        {
            switch (dateFormat)
            {
                case DateFormatEnum.Ddmmyyyy: return "DD/MM/YYYY";
                case DateFormatEnum.Mmddyyyy: return "MM/DD/YYYY";
            }

            throw new ArgumentException("Cannot translate " + dateFormat + " to a DateFormat string");
        }
    }
}
