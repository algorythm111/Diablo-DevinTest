namespace EM.BusinessLogic.Merge.Tags
{
    public class GrantPriceTag : MergeTag
    {
        public GrantPriceTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override object GetValue(params string[] parameters)
        {
            return FormatCurrency(Context.StockOption.Value.GrantPrice);
        }
    }
}
