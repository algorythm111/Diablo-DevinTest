namespace EM.BusinessLogic.Merge.Tags
{
    public class GrantNumberTag : MergeTag
    {
        public GrantNumberTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override object GetValue(params string[] parameters)
        {
            return Context.Award.Value.AwardNumber;
        }
    }
}
