using System.Linq;

namespace EM.BusinessLogic.Merge.Tags
{
    public class GrantCodeTag : MergeTag
    {
        public GrantCodeTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override bool Indexed => true;

        protected override string GetValue(params string[] parameters)
        {
            if (parameters?.Length > 0)
            {
                return Context.Award.Value?.GrantCodes.FirstOrDefault(x => x.ObjectKey == parameters[0])?.ObjectValue;
            }

            return null;
        }
    }
}
