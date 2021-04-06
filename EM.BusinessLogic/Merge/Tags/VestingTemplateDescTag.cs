using System;

namespace EM.BusinessLogic.Merge.Tags
{
    public class VestingTemplateDescTag : MergeTag
    {
        public VestingTemplateDescTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override string GetValue(params string[] parameters)
        {
            throw new NotImplementedException();
        }
    }
}
