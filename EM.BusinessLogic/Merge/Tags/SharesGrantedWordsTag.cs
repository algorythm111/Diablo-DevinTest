using EM.BusinessLogic.Merge.Abstractions;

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

        public override TagGroup TagGroup => TagGroup.Award;

        protected override string GetValue(params string[] parameters)
        {
            decimal? value = sharesGrantedTag.GetSharesGranted();

            if (value.HasValue)
            {
                return Formatters.ConvertToWords(value.Value);
            }

            return null;
        }
    }
}
