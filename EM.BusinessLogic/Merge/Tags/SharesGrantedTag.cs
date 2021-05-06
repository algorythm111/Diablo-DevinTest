using EM.BusinessLogic.Awards;

namespace EM.BusinessLogic.Merge.Tags
{
    public class SharesGrantedTag : MergeTag
    {
        public SharesGrantedTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagClass TagClass => TagClass.Award;

        public decimal? GetSharesGranted()
        {
            var award = Context.Award.Value;

            if (award is IStockOption stockOption)
            {
                return stockOption.SharesGranted;
            }

            if (award is IRestrictedAward restrictedAward)
            {
                return restrictedAward.SharesGranted;
            }

            return null;
        }

        protected override string GetValue(params string[] parameters)
        {
            var number = GetSharesGranted();

            if (number.HasValue)
            {
                return FormatNumber(number.Value);
            }

            return null;
        }
    }
}
