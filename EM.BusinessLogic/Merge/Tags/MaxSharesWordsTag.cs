namespace EM.BusinessLogic.Merge.Tags
{
    public class MaxSharesWordsTag : StringTag
    {
        private readonly MaxSharesTag maxSharesTag;

        public MaxSharesWordsTag(MergeContext mergeContext)
            : base(mergeContext)
        {
            maxSharesTag = new MaxSharesTag(mergeContext);
        }

        protected override string GetValue(params string[] parameters)
        {
            var maxShares = maxSharesTag.GetMaxShares();

            if (maxShares.HasValue)
            {
                return new ToWordsConverter().Convert(maxShares.Value);
            }

            return null;
        }
    }
}
