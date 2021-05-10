using EM.BusinessLogic.Merge.Abstractions;

namespace EM.BusinessLogic.Merge.Tags
{
    public class CountryCodeTag : StringTag
    {
        public CountryCodeTag(MergeContext mergeContext)
            : base(mergeContext, "CountryCode", "ResCountryCode") { }

        protected override string GetValue(params string[] parameters)
        {
            return Context.EquityHolder.Value.ResidentialAddress.CountryCode;
        }
    }
}
