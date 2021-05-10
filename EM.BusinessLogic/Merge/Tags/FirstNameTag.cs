using EM.BusinessLogic.Merge.Abstractions;

namespace EM.BusinessLogic.Merge.Tags
{
    public class FirstNameTag : StringTag
    {
        public FirstNameTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override string GetValue(params string[] parameters)
        {
            return Context.EquityHolder.Value.FirstName;
        }
    }
}
