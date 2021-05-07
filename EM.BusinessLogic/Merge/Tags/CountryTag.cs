namespace EM.BusinessLogic.Merge.Tags
{
    public class CountryTag : MergeTag
    {
        public CountryTag(MergeContext mergeContext)
            : base(mergeContext, "Country", "ResCountry") { }

        public override TagGroup TagGroup => TagGroup.EquityHolder;
        
        protected override string GetValue(params string[] parameters)
        {
            return Context.EquityHolder.Value.ResidentialAddress.Country;
        }
    }
}
