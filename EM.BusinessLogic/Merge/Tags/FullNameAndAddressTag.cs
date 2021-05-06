using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Merge.Tags
{
    public class FullNameAndAddressTag : MergeTag
    {
        private readonly DisplayNameTag nameTag;
        private readonly AddressTag addressTag;

        public FullNameAndAddressTag(MergeContext mergeContext)
            : base(mergeContext)
        {
            addressTag = new AddressTag(mergeContext);
            nameTag = new DisplayNameTag(mergeContext);
        }

        public override TagClass TagClass => TagClass.EquityHolder;

        protected override string GetValue(params string[] parameters)
        {
            var fullName = nameTag.Resolve();
            var address = addressTag.Resolve();

            return fullName + Environment.NewLine + address;
        }
    }
}
