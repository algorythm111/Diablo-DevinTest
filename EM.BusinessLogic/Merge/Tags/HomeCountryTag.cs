namespace EM.BusinessLogic.Merge.Tags
{
    public class HomeCountryTag : MergeTag
    {
        public HomeCountryTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override object GetValue(params string[] parameters)
        {
            return Context.EquityHolder.Value.EquityHolderInfo.HomeCountry;
        }
    }
}
