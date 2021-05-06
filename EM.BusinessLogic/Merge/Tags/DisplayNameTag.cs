namespace EM.BusinessLogic.Merge.Tags
{
    public class DisplayNameTag : MergeTag
    {
        public DisplayNameTag(MergeContext mergeContext)
            : base(mergeContext, "DisplayName", "FullName") { }

        public override TagClass TagClass => TagClass.EquityHolder;
        
        protected override string GetValue(params string[] parameters)
        {
            return Context.EquityHolder.Value.DisplayName.Trim();
        }
    }
}
