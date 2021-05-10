using EM.BusinessLogic.Merge.Abstractions;

namespace EM.BusinessLogic.Merge.Tags
{
    public class VestingTemplateNameTag : StringTag
    {
        public VestingTemplateNameTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagGroup TagGroup => TagGroup.Award;

        protected override string GetValue(params string[] parameters)
        {
            return Context.VestingTemplate.Value.ScheduleName;
        }
    }
}
