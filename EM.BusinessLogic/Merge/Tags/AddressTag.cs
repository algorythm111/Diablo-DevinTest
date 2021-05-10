using EM.BusinessLogic.Merge.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.BusinessLogic.Merge.Tags
{
    public class AddressTag : StringTag
    {
        public AddressTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagGroup TagGroup => TagGroup.EquityHolder;

        protected override string GetValue(params string[] parameters)
        {
            var address = Context.EquityHolder.Value.ResidentialAddress;

            var lines = new List<string>() {
                address.AddressLine1,
                address.AddressLine2,
                address.AddressLine3,
                address.AddressLine4,
                address.City,
                address.State,
                address.Country,
                address.Phone,
            }.Where(x => !string.IsNullOrWhiteSpace(x));

            return string.Join(Environment.NewLine, lines);
        }
    }
}
