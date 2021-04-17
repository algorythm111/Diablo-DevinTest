namespace EM.BusinessLogic.Merge.Tags
{
    public class GrantTypeTag : MergeTag
    {
        public GrantTypeTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override object GetValue(params string[] parameters)
        {
            return Context.Award.Value.AwardType.ToString();
        }
    }
}
