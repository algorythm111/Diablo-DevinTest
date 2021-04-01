namespace EM.Entities.Repositories.Merge.Tags
{
    public class CusipTag : MergeTag
    {
        public CusipTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override string GetValue(params string[] parameters)
        {
            return Context.Company.Value.CUSIP;
        }
    }
}
