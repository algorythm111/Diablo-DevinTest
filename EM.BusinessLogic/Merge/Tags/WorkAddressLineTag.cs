using System.Linq;

namespace EM.BusinessLogic.Merge.Tags
{
    public class WorkAddressLineTag : MergeTag
    {
        public WorkAddressLineTag(MergeContext mergeContext)
            : base(mergeContext, "WorkAddressLine", "WorkAddr") { }

        public override bool Indexed => true;

        public override TagClass TagClass => TagClass.EquityHolder;
        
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
