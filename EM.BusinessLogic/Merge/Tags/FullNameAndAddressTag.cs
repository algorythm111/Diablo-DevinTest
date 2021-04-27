using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Merge.Tags
{
    public class FullNameAndAddressTag : StringTag
    {
        private readonly DisplayNameTag nameTag;
        private readonly AddressTag addressTag;

        public FullNameAndAddressTag(MergeContext mergeContext)
            : base(mergeContext)
        {
            addressTag = new AddressTag(mergeContext);
            nameTag = new DisplayNameTag(mergeContext);
        }

        protected override string GetValue(params string[] parameters)
        {
            var fullName = nameTag.Resolve();
            var address = addressTag.Resolve();

            return fullName + Environment.NewLine + address;
        }
    }
}
