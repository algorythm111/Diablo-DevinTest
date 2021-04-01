using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Repositories.Merge.Tags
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

        public override string GetValue(params string[] parameters)
        {
            var fullName = nameTag.GetValue();
            var address = addressTag.GetValue();

            return fullName + Environment.NewLine + address;
        }
    }
}
