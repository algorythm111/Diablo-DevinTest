namespace EM.BusinessLogic.Merge.Tags
{
    public class NumberOfSharesWordsTag : MergeTag
    {
        private readonly NumberOfSharesTag numberOfSharesTag;

        public NumberOfSharesWordsTag(MergeContext mergeContext)
            : base(mergeContext)
        {
            numberOfSharesTag = new NumberOfSharesTag(Context);
        }

        protected override object GetValue(params string[] parameters)
        {
            decimal value = numberOfSharesTag.GetSharesIssued();
            return new ToWordsConverter().Convert(value);
        }
    }
}
