using EM.BusinessLogic.Merge.Abstractions;
using System.Collections.Generic;
using System.Linq;

namespace EM.BusinessLogic.Merge.Tags
{
    public class AddressLineTag : StringTag
    {
        public AddressLineTag(MergeContext mergeContext)
            : base(mergeContext, "AddressLine", "ResAddr") { }

        public override TagGroup TagGroup => TagGroup.EquityHolder;

        public override IEnumerable<int> IndexRange => Enumerable.Range(1, 4);

        protected override string GetValue(params string[] parameters)
        {
            var address = Context.EquityHolder.Value.ResidentialAddress;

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
