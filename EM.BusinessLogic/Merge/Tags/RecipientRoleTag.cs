using System;

namespace EM.BusinessLogic.Merge.Tags
{
    public class RecipientRoleTag : MergeTag
    {
        public RecipientRoleTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override string GetValue(params string[] parameters)
        {
            throw new NotImplementedException();
        }
    }
}
