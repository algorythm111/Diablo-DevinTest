using EM.BusinessLogic.Merge.Abstractions;
using EM.Utilities.Extensions;

namespace EM.BusinessLogic.Merge.Tags
{
    public class GrantActionSetupTag : StringTag
    {
        public GrantActionSetupTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override string GetValue(params string[] parameters)
        {
            return Context.Award.Value.GrantActionSetup.GetDescription();
        }
    }
}
