using EM.BusinessLogic.Merge.Abstractions;
using System.Linq;

namespace EM.BusinessLogic.Merge.Tags
{
    public class UserCodeTag : StringTag
    {
        public UserCodeTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override bool Indexed => true;

        protected override string GetValue(params string[] parameters)
        {
            if (parameters?.Length > 0)
            {
                var equityHolder = Context.EquityHolder.Value;
                var userCodes = equityHolder.EquityHolderBrokerData.UserCodes;
                return userCodes.FirstOrDefault(x => x.ObjectKey == parameters[0])?.ObjectValue;
            }

            return null;
        }
    }
}
