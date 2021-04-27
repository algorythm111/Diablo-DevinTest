using EM.BusinessLogic.Merge.Abstractions;

namespace EM.BusinessLogic.Merge.Tags
{
    public class HomeCountryTag : StringTag
    {
        public HomeCountryTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override string GetValue(params string[] parameters)
        {
            return Context.EquityHolder.Value.EquityHolderInfo.HomeCountry;
        }
    }
}
