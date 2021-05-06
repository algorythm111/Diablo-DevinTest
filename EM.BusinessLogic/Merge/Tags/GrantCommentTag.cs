namespace EM.BusinessLogic.Merge.Tags
{
    public class GrantCommentTag : MergeTag
    {
        public GrantCommentTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagClass TagClass => TagClass.Award;

        protected override string GetValue(params string[] parameters)
        {
            return Context.Award.Value.AwardComment;
        }
    }
}
