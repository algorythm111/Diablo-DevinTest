using System.Linq;

namespace EM.BusinessLogic.Merge.Tags
{
    public class UserCodeTag : MergeTag
    {
        public UserCodeTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override string GetValue(params string[] parameters)
        {
            if (parameters != null && parameters.Any())
            {
                return Context.EquityHolder.Value?.EquityHolderBrokerData.UserCodes.FirstOrDefault(x => x.ObjectKey == parameters[0])?.ObjectValue;
            }

            return null;
        }

        public override bool Indexed => true;
    }
}
