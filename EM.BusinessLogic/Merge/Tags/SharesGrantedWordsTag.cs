using Humanizer;

namespace EM.BusinessLogic.Merge.Tags
{
    public class SharesGrantedWordsTag : MergeTag
    {
        public SharesGrantedWordsTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override string GetValue(params string[] parameters)
        {
            return ((int)Context.StockOption.Value.SharesGranted).ToWords();
        }
    }
}
