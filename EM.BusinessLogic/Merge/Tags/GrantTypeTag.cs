namespace EM.BusinessLogic.Merge.Tags
{
    public class GrantTypeTag : MergeTag
    {
        public GrantTypeTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagGroup TagGroup => TagGroup.Award;

        protected override string GetValue(params string[] parameters)
        {
            return Context.Award.Value.AwardType.ToString();
        }
    }
}
