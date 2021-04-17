using System;

namespace EM.BusinessLogic.Merge.Tags
{
    public class IssueDateTag : MergeTag
    {
        public IssueDateTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override object GetValue(params string[] parameters)
        {
            DateTime? issueDate = Context.SecurityTransaction.Value.IssueDate;
            return Format(issueDate);
        }
    }
}
