namespace EM.BusinessLogic.Merge.Tags
{
    public class GrantPriceTag : MergeTag
    {
        public GrantPriceTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override string GetValue(params string[] parameters)
        {
            return Context.StockOption.Value.GrantPrice.ToString();
        }
    }
}
