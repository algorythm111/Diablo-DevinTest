namespace EM.BusinessLogic.Merge.Tags
{
    public class SharesGrantedWordsTag : MergeTag
    {
        public SharesGrantedWordsTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override string GetValue(params string[] parameters)
        {
            return Words(Context.StockOption.Value.SharesGranted);
        }
    }
}
