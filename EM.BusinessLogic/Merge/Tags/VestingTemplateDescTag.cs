using System;

namespace EM.BusinessLogic.Merge.Tags
{
    public class VestingTemplateDescTag : MergeTag
    {
        public VestingTemplateDescTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagClass TagClass => TagClass.Award;

        protected override string GetValue(params string[] parameters)
        {
            return Context.VestingTemplate.Value.Description;
        }
    }
}
