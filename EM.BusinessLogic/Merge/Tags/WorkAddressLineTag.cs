using System.Collections.Generic;
using EM.BusinessLogic.Merge.Abstractions;
using System.Linq;

namespace EM.BusinessLogic.Merge.Tags
{
    public class WorkAddressLineTag : StringTag
    {
        public WorkAddressLineTag(MergeContext mergeContext)
            : base(mergeContext, "WorkAddressLine", "WorkAddr") { }

        public override IEnumerable<int> IndexRange => Enumerable.Range(1, 4);

        public override TagGroup TagGroup => TagGroup.EquityHolder;

        protected override string GetValue(params string[] parameters)
        {
            var address = Context.EquityHolder.Value.BusinessAddress;

            switch (parameters?.FirstOrDefault())
            {
                case "1": return address.AddressLine1;
                case "2": return address.AddressLine2;
                case "3": return address.AddressLine3;
                case "4": return address.AddressLine4;
                default:
                    break;
            }

            return null;
        }
    }
}
