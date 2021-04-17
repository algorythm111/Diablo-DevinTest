using System;

namespace EM.BusinessLogic.Merge.Tags
{
    public class MaxSharesTag : MergeTag
    {
        public MaxSharesTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public decimal? GetMaxShares()
        {
            throw new NotImplementedException();
        }

        protected override object GetValue(params string[] parameters)
        {
            throw new NotImplementedException();
        }
    }
}
