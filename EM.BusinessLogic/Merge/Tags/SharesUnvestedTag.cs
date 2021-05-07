using EM.BusinessLogic.Awards;

namespace EM.BusinessLogic.Merge.Tags
{
    public class SharesUnvestedTag : MergeTag
    {
        public SharesUnvestedTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagGroup TagGroup => TagGroup.Award;

        public decimal? GetUnvestedShares()
        {
            var award = Context.Award.Value;

            if (award is IStockOption stockOption)
            {
                return stockOption.UnvestedShares;
            }
            if (award is IRestrictedAward restrictedAward)
            {
                return restrictedAward.UnvestedShares;
            }

            return null;
        }

        protected override string GetValue(params string[] parameters)
        {
            decimal? shares = GetUnvestedShares();
            if (shares.HasValue)
            {
                return FormatNumber(shares.Value);
            }

            return null;
        }
    }
}
