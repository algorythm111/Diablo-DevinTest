namespace EM.BusinessLogic.Merge.Tags
{
    public class SharesGrantedWordsTag : StringTag
    {
        private readonly SharesGrantedTag sharesGrantedTag;

        public SharesGrantedWordsTag(MergeContext mergeContext)
            : base(mergeContext)
        {
            sharesGrantedTag = new SharesGrantedTag(Context);
        }

        protected override string GetValue(params string[] parameters)
        {
            decimal? value = sharesGrantedTag.GetSharesGranted();

            if (value.HasValue)
            {
                return new ToWordsConverter().Convert(value.Value);
            }

            return null;
        }
    }
}
