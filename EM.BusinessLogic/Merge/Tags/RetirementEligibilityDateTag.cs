using EM.BusinessLogic.Merge.Abstractions;
using System;

namespace EM.BusinessLogic.Merge.Tags
{
    public class RetirementEligibilityDateTag : DateTag
    {
        public RetirementEligibilityDateTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagGroup TagGroup => TagGroup.EquityHolder;

        protected override DateTime? GetValue(params string[] parameters)
        {
            return Context.EquityHolder.Value.RetirementEligibilityDate;
        }
    }
}
