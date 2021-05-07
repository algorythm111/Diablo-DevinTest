namespace EM.BusinessLogic.Merge.Tags
{
    public class CompanyNameTag : MergeTag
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
