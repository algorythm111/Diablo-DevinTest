namespace EM.BusinessLogic.Merge.Tags
{
    public class GrantPriceTag : MergeTag
    {
        public GrantPriceTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagClass TagClass => TagClass.Award;

        protected override string GetValue(params string[] parameters)
        {
            return FormatCurrency(Context.StockOption.Value.GrantPrice);
        }
    }
}
