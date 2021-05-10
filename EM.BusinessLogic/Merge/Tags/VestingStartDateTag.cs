using EM.BusinessLogic.Merge.Abstractions;
using System;

namespace EM.BusinessLogic.Merge.Tags
{
    public class VestingStartDateTag : DateTag
    {
        public VestingStartDateTag(MergeContext mergeContext) : base(mergeContext) { }

        public override TagGroup TagGroup => TagGroup.Award;

        protected override DateTime? GetValue(params string[] parameters)
        {
            return Context.Award.Value.VestingStartDate;
        }
    }
}
