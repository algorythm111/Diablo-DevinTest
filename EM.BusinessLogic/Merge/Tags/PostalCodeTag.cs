using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Merge.Tags
{
    public class PostalCodeTag : MergeTag
    {
        public PostalCodeTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override string GetValue(params string[] parameters)
        {
            return Context.EquityHolder.Value.ResidentialAddress.PostalCode;
        }
    }
}
