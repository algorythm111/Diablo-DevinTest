namespace EM.BusinessLogic.Merge.Tags
{
    public class MaxSharesWordsTag : MaxSharesTag
    {
        public MaxSharesWordsTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override string GetValue(params string[] parameters)
        {
            var maxShares = Resolve(parameters);

            if (int.TryParse(maxShares, out int value))
            {
                return new ToWordsConverter().Convert(value);
            }

            return null;
        }
    }
}
