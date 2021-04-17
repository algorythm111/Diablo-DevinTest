namespace EM.BusinessLogic.Merge.Tags
{
    public class CompanyNameTag : MergeTag
    {
        public CompanyNameTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override object GetValue(params string[] parameters)
        {
            return Context.Company.Value.CompanyName;
        }
    }
}
