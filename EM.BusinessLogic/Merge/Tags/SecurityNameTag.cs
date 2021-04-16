namespace EM.BusinessLogic.Merge.Tags
{
    public class SecurityNameTag : MergeTag
    {
        public SecurityNameTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override string GetValue(params string[] parameters)
        {
            return Context.SecurityTransaction.Value.Security.SecurityName;
        }
    }
}
