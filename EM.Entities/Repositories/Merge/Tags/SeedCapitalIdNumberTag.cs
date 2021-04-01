using EM.Entities.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Repositories.Merge.Tags
{
    public class SeedCapitalIdNumberTag : MergeTag
    {
        public SeedCapitalIdNumberTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override string GetValue(params string[] parameters)
        {
            return Context.SeedCapitalIssuance.Value.SeedCapitalIdNumber;
        }
    }
}
