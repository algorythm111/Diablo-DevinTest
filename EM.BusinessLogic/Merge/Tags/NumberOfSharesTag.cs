using EM.BusinessLogic.Merge.Abstractions;

namespace EM.BusinessLogic.Merge.Tags
{
    public class NumberOfSharesTag : NumberTag
    {
        public NumberOfSharesTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public decimal GetSharesIssued()
        {
            return Context.SecurityTransaction.Value.SharesIssued;
        }

        public override TagGroup TagGroup => TagGroup.Award;

        protected override decimal? GetValue(params string[] parameters)
        {
            return GetSharesIssued();
        }
    }
}
