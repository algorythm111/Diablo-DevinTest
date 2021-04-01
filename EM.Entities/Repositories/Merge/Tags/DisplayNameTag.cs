using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Repositories.Merge.Tags
{
    public class DisplayNameTag : MergeTag
    {
        public DisplayNameTag(MergeContext mergeContext)
            : base(mergeContext, "DisplayName", "FullName") { }

        public override string GetValue(params string[] parameters)
        {
            return Context.EquityHolder.Value.DisplayName;
        }
    }
}
