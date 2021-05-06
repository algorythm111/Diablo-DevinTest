namespace EM.BusinessLogic.Merge.Tags
{
    public class CountryCodeTag : MergeTag
    {
        public CountryCodeTag(MergeContext mergeContext)
            : base(mergeContext, "CountryCode", "ResCountryCode") { }

        public override TagClass TagClass => TagClass.EquityHolder;
        
        protected override string GetValue(params string[] parameters)
        {
            return Context.EquityHolder.Value.ResidentialAddress.CountryCode;
        }
    }
}
