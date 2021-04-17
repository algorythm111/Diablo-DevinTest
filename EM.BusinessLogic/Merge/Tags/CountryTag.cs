namespace EM.BusinessLogic.Merge.Tags
{
    public class CountryTag : MergeTag
    {
        public CountryTag(MergeContext mergeContext)
            : base(mergeContext, "Country", "ResCountry") { }

        protected override object GetValue(params string[] parameters)
        {
            return Context.EquityHolder.Value.ResidentialAddress.Country;
        }
    }
}
