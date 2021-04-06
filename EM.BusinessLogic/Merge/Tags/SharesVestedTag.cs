namespace EM.BusinessLogic.Merge.Tags
{
    public class SharesVestedTag : MergeTag
    {
        public SharesVestedTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override string GetValue(params string[] parameters)
        {
            return Context.StockOption.Value?.SharesVested.ToString();
        }
    }
}
