using EM.BusinessLogic.Merge.Abstractions;

namespace EM.BusinessLogic.Merge.Tags
{
    public class CountryTag : StringTag
    {
        public CountryTag(MergeContext mergeContext)
            : base(mergeContext, "Country", "ResCountry") { }

        protected override string GetValue(params string[] parameters)
        {
            return Context.EquityHolder.Value.ResidentialAddress.Country;
        }
    }
}
