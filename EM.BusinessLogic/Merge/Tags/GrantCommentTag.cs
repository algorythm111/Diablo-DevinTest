namespace EM.BusinessLogic.Merge.Tags
{
    public class GrantCommentTag : MergeTag
    {
        public GrantCommentTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override string GetValue(params string[] parameters)
        {
            return Context.Award.Value?.AwardComment;
        }
    }
}
