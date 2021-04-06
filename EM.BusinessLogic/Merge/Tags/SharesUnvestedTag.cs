namespace EM.BusinessLogic.Merge.Tags
{
    public class SharesUnvestedTag : MergeTag
    {
        public SharesUnvestedTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override string GetValue(params string[] parameters)
        {
            return Context.StockOption.Value?.UnvestedShares.ToString();
        }
    }
}
