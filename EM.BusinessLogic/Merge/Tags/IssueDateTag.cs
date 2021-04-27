using System;

namespace EM.BusinessLogic.Merge.Tags
{
    public class IssueDateTag : StringTag
    {
        public IssueDateTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override string GetValue(params string[] parameters)
        {
            DateTime? issueDate = Context.SecurityTransaction.Value.IssueDate;
            return Format(issueDate);
        }
    }
}
