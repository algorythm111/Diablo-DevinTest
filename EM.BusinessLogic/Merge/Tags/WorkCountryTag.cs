namespace EM.BusinessLogic.Merge.Tags
{
    public class WorkCountryTag : MergeTag
    {
        public WorkCountryTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override string GetValue(params string[] parameters)
        {
            return Context.EquityHolder.Value.BusinessAddress.Country;
        }
    }
}
