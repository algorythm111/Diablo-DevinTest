namespace EM.BusinessLogic.Merge.Tags
{
    public class DisplayNameTag : MergeTag
    {
        public DisplayNameTag(MergeContext mergeContext)
            : base(mergeContext, "DisplayName", "FullName") { }

        protected override string GetValue(params string[] parameters)
        {
            return Context.EquityHolder.Value.DisplayName.Trim();
        }
    }
}
