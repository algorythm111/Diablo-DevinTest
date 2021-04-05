
namespace EM.BusinessLogic.Merge.Tags
{
    public class IssueDateTag : MergeTag
    {
        public IssueDateTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override string GetValue(params string[] parameters)
        {
            return Format(Context.SecurityTransaction.Value?.IssueDate);
        }
    }
}
