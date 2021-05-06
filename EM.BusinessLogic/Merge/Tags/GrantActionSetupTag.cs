using EM.Utilities.Extensions;

namespace EM.BusinessLogic.Merge.Tags
{
    public class GrantActionSetupTag : MergeTag
    {
        public GrantActionSetupTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagClass TagClass => TagClass.Award;

        protected override string GetValue(params string[] parameters)
        {
            return Context.Award.Value.GrantActionSetup.GetDescription();
        }
    }
}
