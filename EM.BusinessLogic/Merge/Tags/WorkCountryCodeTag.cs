using EM.BusinessLogic.Merge.Abstractions;

namespace EM.BusinessLogic.Merge.Tags
{
    public class WorkCountryCodeTag : StringTag
    {
        public WorkCountryCodeTag(MergeContext mergeContext)
            : base(mergeContext, "WorkCountryCode") { }

        public override TagGroup TagGroup => TagGroup.EquityHolder;
        
        protected override string GetValue(params string[] parameters)
        {
            return Context.EquityHolder.Value.BusinessAddress.CountryCode;
        }
    }
}
