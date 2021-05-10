using EM.BusinessLogic.Merge.Abstractions;

namespace EM.BusinessLogic.Merge.Tags
{
    public class CompanyNameTag : StringTag
    {
        public CompanyNameTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagGroup TagGroup => TagGroup.Company;
         
        protected override string GetValue(params string[] parameters)
        {
            return Context.Company.Value.CompanyName;
        }
    }
}
