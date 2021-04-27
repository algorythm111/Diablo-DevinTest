using System;

namespace EM.BusinessLogic.Merge.Tags
{
    public class MaxSharesTag : StringTag
    {
        public MaxSharesTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public decimal? GetMaxShares()
        {
            throw new NotImplementedException();
        }

        protected override string GetValue(params string[] parameters)
        {
            var maxShares = GetMaxShares();

            if (maxShares.HasValue)
            {
                return FormatNumber(maxShares.Value);
            }

            return null;
        }
    }
}
