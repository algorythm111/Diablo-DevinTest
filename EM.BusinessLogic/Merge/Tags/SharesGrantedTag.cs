namespace EM.BusinessLogic.Merge.Tags
{
    public class SharesGrantedTag : MergeTag
    {
        public SharesGrantedTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override string GetValue(params string[] parameters)
        {
            return Context.StockOption.Value.SharesGranted.ToString();
        }
    }
}
