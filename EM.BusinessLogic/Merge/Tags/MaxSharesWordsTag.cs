using EM.BusinessLogic.Merge.Abstractions;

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

        public override TagGroup TagGroup => TagGroup.Award;

        protected override string GetValue(params string[] parameters)
        {
            var maxShares = maxSharesTag.GetMaxShares();

            if (maxShares.HasValue)
            {
                return Formatters.ConvertToWords(maxShares.Value);
            }

            return null;
        }
    }
}
