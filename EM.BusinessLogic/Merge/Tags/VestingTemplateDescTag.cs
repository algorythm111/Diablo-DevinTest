using System;

namespace EM.BusinessLogic.Merge.Tags
{
    public class VestingTemplateDescTag : MergeTag
    {
        public VestingTemplateDescTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagGroup TagGroup => TagGroup.Award;

        protected override string GetValue(params string[] parameters)
        {
            return Context.VestingTemplate.Value.Description;
        }
    }
}
