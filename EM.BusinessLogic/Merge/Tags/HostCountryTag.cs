namespace EM.BusinessLogic.Merge.Tags
{
    public class HostCountryTag : MergeTag
    {
        public HostCountryTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagGroup TagGroup => TagGroup.EquityHolder;

        protected override string GetValue(params string[] parameters)
        {
            return Context.EquityHolder.Value.EquityHolderInfo.HostCountry;
        }
    }
}
