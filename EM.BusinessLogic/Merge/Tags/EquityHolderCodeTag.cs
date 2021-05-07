using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Merge.Tags
{
    public class EquityHolderCodeTag : MergeTag
    {
        public EquityHolderCodeTag(MergeContext mergeContext)
            : base(mergeContext, "ParticipantId", "EquityHolderCode") { }

        public override TagGroup TagGroup => TagGroup.EquityHolder;

        protected override string GetValue(params string[] parameters)
        {
            return Context.EquityHolder.Value.EquityHolderCode;
        }
    }
}
