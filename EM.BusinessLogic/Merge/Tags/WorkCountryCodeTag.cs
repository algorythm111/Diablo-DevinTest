namespace EM.BusinessLogic.Merge.Tags
{
    public class WorkCountryCodeTag : MergeTag
    {
        public WorkCountryCodeTag(MergeContext mergeContext)
            : base(mergeContext, "WorkCountryCode") { }

        protected override string GetValue(params string[] parameters)
        {
            return Context.EquityHolder.Value.BusinessAddress.CountryCode;
        }
    }
}
