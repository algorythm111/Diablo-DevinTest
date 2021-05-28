using EM.BusinessLogic.Merge.Abstractions;
using System;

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

        public override TagGroup TagGroup => TagGroup.EquityHolder;

        protected override string GetValue(params string[] parameters)
        {
            var fullName = nameTag.Resolve().Text;
            var address = addressTag.Resolve().Text;

            return fullName + Environment.NewLine + address;
        }
    }
}
