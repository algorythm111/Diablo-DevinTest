namespace EM.BusinessLogic.Merge.Tags
{
    public class VestingTemplateNameTag : MergeTag
    {
        public VestingTemplateNameTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagClass TagClass => TagClass.Award;

        protected override string GetValue(params string[] parameters)
        {
            return Context.VestingTemplate.Value.ScheduleName;
        }
    }
}
