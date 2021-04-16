namespace EM.BusinessLogic.Merge.Tags
{
    public class MaxSharesWordsTag : MergeTag
    {
        private readonly MaxSharesTag maxSharesTag;

        public MaxSharesWordsTag(MergeContext mergeContext)
            : base(mergeContext)
        {
            maxSharesTag = new MaxSharesTag(mergeContext);
        }

        protected override string GetValue(params string[] parameters)
        {
            var maxShares = maxSharesTag.Resolve(parameters);

            if (int.TryParse(maxShares, out int value))
            {
                return new ToWordsConverter().Convert(value);
            }

            return null;
        }
    }
}
