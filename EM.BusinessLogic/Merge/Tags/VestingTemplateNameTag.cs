namespace EM.BusinessLogic.Merge.Tags
{
    public class VestingTemplateNameTag : MergeTag
    {
        public VestingTemplateNameTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override object GetValue(params string[] parameters)
        {
            return Context.VestingTemplate.Value.ScheduleName;
        }
    }
}
