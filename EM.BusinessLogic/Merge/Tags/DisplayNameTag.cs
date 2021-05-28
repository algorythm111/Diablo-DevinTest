using EM.BusinessLogic.Merge.Abstractions;

namespace EM.BusinessLogic.Merge.Tags
{
    public class DisplayNameTag : StringTag
    {
        public DisplayNameTag(MergeContext mergeContext)
            : base(mergeContext, "DisplayName", "FullName") { }

        public override TagGroup TagGroup => TagGroup.EquityHolder;
        
        protected override string GetValue(params string[] parameters)
        {
            return Context.EquityHolder.Value.DisplayName.Trim();
        }
    }
}
