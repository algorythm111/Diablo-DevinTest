using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Repositories.Merge.Tags
{
    public class EquityHolderCodeTag : MergeTag
    {
        public EquityHolderCodeTag(MergeContext mergeContext)
            : base(mergeContext, "ParticipantId", "EquityHolderCode") { }

        public override string GetValue(params string[] parameters)
        {
            return Context.EquityHolder.Value.EquityHolderCode;
        }
    }
}
