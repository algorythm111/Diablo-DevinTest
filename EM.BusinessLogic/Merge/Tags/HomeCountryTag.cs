namespace EM.BusinessLogic.Merge.Tags
{
    public class HomeCountryTag : MergeTag
    {
        public HomeCountryTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagClass TagClass => TagClass.EquityHolder;

        protected override string GetValue(params string[] parameters)
        {
            return Context.EquityHolder.Value.EquityHolderInfo.HomeCountry;
        }
    }
}
