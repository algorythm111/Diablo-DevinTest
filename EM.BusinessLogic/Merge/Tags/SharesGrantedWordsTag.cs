namespace EM.BusinessLogic.Merge.Tags
{
    public class SharesGrantedWordsTag : MergeTag
    {
        private readonly SharesGrantedTag sharesGrantedTag;

        public SharesGrantedWordsTag(MergeContext mergeContext)
            : base(mergeContext)
        {
            sharesGrantedTag = new SharesGrantedTag(Context);
        }

        public override TagClass TagClass => TagClass.Award;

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
