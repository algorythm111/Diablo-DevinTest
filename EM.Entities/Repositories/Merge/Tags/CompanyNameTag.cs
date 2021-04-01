namespace EM.Entities.Repositories.Merge.Tags
{
    public class CompanyNameTag : MergeTag
    {
        public CompanyNameTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override string GetValue(params string[] parameters)
        {
            return Context.Company.Value.CompanyName;
        }
    }
}
