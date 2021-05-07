namespace EM.BusinessLogic.Merge.Tags
{
    public class GrantNumberTag : MergeTag
    {
        public GrantNumberTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagGroup TagGroup => TagGroup.Award;

        protected override string GetValue(params string[] parameters)
        {
            return Context.Award.Value.AwardNumber;
        }
    }
}
