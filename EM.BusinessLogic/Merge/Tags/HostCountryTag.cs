namespace EM.BusinessLogic.Merge.Tags
{
    public class HostCountryTag : MergeTag
    {
        public HostCountryTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override object GetValue(params string[] parameters)
        {
            return Context.EquityHolder.Value.EquityHolderInfo.HostCountry;
        }
    }
}
