using EM.Entities.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Repositories.Merge.Tags
{
    public class SeedIssueDateTag : MergeTag
    {
        public SeedIssueDateTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override string GetValue(params string[] parameters)
        {
            var date = Context.SeedCapitalIssuance.Value.DateIssued;
            var dateFormat = Context.Company.Value.DateFormat;
            var format = DateFormatTranslator.TranslateDateFormat(dateFormat);
            return date.ToString(format);
        }
    }
}
