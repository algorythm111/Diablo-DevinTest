using System.Linq;

namespace EM.BusinessLogic.Merge.Tags
{
    public class UserCodeTag : MergeTag
    {
        public UserCodeTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override bool Indexed => true;

        public override TagGroup TagGroup => TagGroup.EquityHolder;
        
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
