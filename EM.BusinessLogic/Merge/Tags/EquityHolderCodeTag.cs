using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Merge.Tags
{
    public class EquityHolderCodeTag : StringTag
    {
        public EquityHolderCodeTag(MergeContext mergeContext)
            : base(mergeContext, "ParticipantId", "EquityHolderCode") { }

        protected override string GetValue(params string[] parameters)
        {
            return Context.EquityHolder.Value.EquityHolderCode;
        }
    }
}
