using System.Collections.Generic;
using EM.BusinessLogic.Merge.Abstractions;
using System.Linq;

namespace EM.BusinessLogic.Merge.Tags
{
    public class UserCodeTag : StringTag
    {
        public UserCodeTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagGroup TagGroup => TagGroup.EquityHolder;

        public override IEnumerable<int> IndexRange => Enumerable.Range(1, 12);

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
