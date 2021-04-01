using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Repositories.Merge.Tags
{
    public class PostalCodeTag : MergeTag
    {
        public PostalCodeTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override string GetValue(params string[] parameters)
        {
            return Context.EquityHolder.Value.ResidentialAddress.PostalCode;
        }
    }
}
