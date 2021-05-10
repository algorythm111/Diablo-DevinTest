using EM.BusinessLogic.Merge.Abstractions;
using System;

namespace EM.BusinessLogic.Merge.Tags
{
    public class MaxSharesTag : NumberTag
    {
        public MaxSharesTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public decimal? GetMaxShares()
        {
            throw new NotImplementedException();
        }

        protected override decimal? GetValue(params string[] parameters)
        {
            return GetMaxShares();
        }
    }
}
