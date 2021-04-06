using System;

namespace EM.BusinessLogic.Merge.Tags
{
    public class AllVestSegsTag : MergeTag
    {
        public AllVestSegsTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override string GetValue(params string[] parameters)
        {
            throw new NotImplementedException();
        }
    }
}
