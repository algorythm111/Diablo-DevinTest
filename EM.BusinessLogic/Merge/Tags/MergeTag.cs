using EM.BusinessLogic.Companies.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Merge.Tags
{
    public abstract class MergeTag
    {
        // [[FirstNAME]], [[FULLNAME]]
        // [[Partner:PhoneNumberStockPlanServicesTeam|800-598-2635]]
        // [[HexToken:64:2:444|#]], [[DigitToken:6|#]]

        public List<string> Keys { get; } = new List<string>();

        protected MergeContext Context;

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

        public abstract string GetValue(params string[] parameters);

        public virtual bool Indexed { get; } = false;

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
