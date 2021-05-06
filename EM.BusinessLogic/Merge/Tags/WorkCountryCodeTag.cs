namespace EM.BusinessLogic.Merge.Tags
{
    public class WorkCountryCodeTag : MergeTag
    {
        public WorkCountryCodeTag(MergeContext mergeContext)
            : base(mergeContext, "WorkCountryCode") { }

        public override TagClass TagClass => TagClass.EquityHolder;
        
        protected override string GetValue(params string[] parameters)
        {
            return Context.EquityHolder.Value.BusinessAddress.CountryCode;
        }
    }
}
