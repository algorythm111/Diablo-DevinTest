namespace EM.BusinessLogic.Merge.Tags
{
    public class SharesGrantedWordsTag : MergeTag
    {
        public SharesGrantedWordsTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override string GetValue(params string[] parameters)
        {
            decimal value = Context.StockOption.Value.SharesGranted;
            return new ToWordsConverter().Convert(value);
        }
    }
}
