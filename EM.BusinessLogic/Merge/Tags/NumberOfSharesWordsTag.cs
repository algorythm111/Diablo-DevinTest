using EM.BusinessLogic.Merge.Abstractions;

namespace EM.BusinessLogic.Merge.Tags
{
    public class NumberOfSharesWordsTag : StringTag
    {
        private readonly NumberOfSharesTag numberOfSharesTag;

        public NumberOfSharesWordsTag(MergeContext mergeContext)
            : base(mergeContext)
        {
            numberOfSharesTag = new NumberOfSharesTag(Context);
        }

        public override TagGroup TagGroup => TagGroup.Award;

        protected override string GetValue(params string[] parameters)
        {
            decimal value = numberOfSharesTag.GetSharesIssued();
            return Formatters.ConvertToWords(value);
        }
    }
}
