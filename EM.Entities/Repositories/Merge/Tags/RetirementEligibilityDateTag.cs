using EM.Entities.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Repositories.Merge.Tags
{
    public class RetirementEligibilityDateTag : MergeTag
    {
        public RetirementEligibilityDateTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override string GetValue(params string[] parameters)
        {
            var date = Context.EquityHolder.Value.RetirementEligibilityDate;

            if (date.HasValue)
            {
                var dateFormat = Context.Company.Value.DateFormat;
                var format = DateFormatTranslator.TranslateDateFormat(dateFormat);

                return date.Value.ToString(format);
            }

            return null;
        }
    }
}
