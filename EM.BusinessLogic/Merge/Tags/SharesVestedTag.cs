using EM.BusinessLogic.Awards;

namespace EM.BusinessLogic.Merge.Tags
{
    public class SharesVestedTag : MergeTag
    {
        public SharesVestedTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagClass TagClass => TagClass.Award;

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

        protected override string GetValue(params string[] parameters)
        {
            decimal? sharesVested = GetSharesVested();
            if (sharesVested.HasValue)
            {
                return FormatNumber(sharesVested.Value);
            }

            return null;
        }
    }
}
