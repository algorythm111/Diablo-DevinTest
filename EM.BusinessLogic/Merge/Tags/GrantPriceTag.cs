using EM.BusinessLogic.Merge.Abstractions;

namespace EM.BusinessLogic.Merge.Tags
{
    public class GrantPriceTag : CurrencyTag
    {
        public GrantPriceTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override decimal? GetValue(params string[] parameters)
        {
            return Context.StockOption.Value.GrantPrice;
        }
    }
}
