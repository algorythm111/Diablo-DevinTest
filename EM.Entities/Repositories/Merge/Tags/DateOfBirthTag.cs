using EM.Entities.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Repositories.Merge.Tags
{
    public class DateOfBirthTag : MergeTag
    {
        public DateOfBirthTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override string GetValue(params string[] parameters)
        {
            var dateOfBirth = Context.EquityHolder.Value.DateOfBirth;

            if (dateOfBirth.HasValue)
            {
                var dateFormat = Context.Company.Value.DateFormat;
                var format = DateFormatTranslator.TranslateDateFormat(dateFormat);

                return dateOfBirth.Value.ToString(format);
            }

            return null;
        }
    }
}
