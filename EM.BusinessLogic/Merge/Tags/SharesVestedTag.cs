using EM.BusinessLogic.Merge.Abstractions;
using EM.BusinessLogic.Awards;

namespace EM.BusinessLogic.Merge.Tags
{
    public class SharesVestedTag : NumberTag
    {
        public SharesVestedTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagGroup TagGroup => TagGroup.Award;

        public decimal? GetSharesVested()
        {
            var award = Context.Award.Value;

            if (award is IStockOption stockOption)
            {
                return stockOption.SharesVested;
            }
            if (award is IRestrictedAward restrictedAward)
            {
                return restrictedAward.SharesVested;
            }

            return null;
        }

        protected override decimal? GetValue(params string[] parameters)
        {
            return GetSharesVested();
        }
    }
}
