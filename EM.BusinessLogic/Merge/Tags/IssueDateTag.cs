using EM.BusinessLogic.Merge.Abstractions;
using System;

namespace EM.BusinessLogic.Merge.Tags
{
    public class IssueDateTag : DateTag
    {
        public IssueDateTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagGroup TagGroup => TagGroup.SecurityTransaction;

        protected override DateTime? GetValue(params string[] parameters)
        {
            var issueDate = Context.SecurityTransaction.Value.IssueDate;
            return issueDate;
        }
    }
}
