namespace EM.BusinessLogic.Merge.Tags
{
    public class NumberOfSharesWordsTag : MergeTag
    {
        public NumberOfSharesWordsTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override string GetValue(params string[] parameters)
        {
            decimal value = Context.SecurityTransaction.Value.SharesIssued;
            return new ToWordsConverter().Convert(value);
        }
    }
}
