using System;

namespace EM.BusinessLogic.Merge.Tags
{
    public class AnnualSumSegsTag : MergeTag
    {
        public AnnualSumSegsTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override string GetValue(params string[] parameters)
        {
            throw new NotImplementedException();
        }
    }
}
