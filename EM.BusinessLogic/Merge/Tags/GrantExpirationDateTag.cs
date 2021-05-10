using EM.BusinessLogic.Merge.Abstractions;
using System;

namespace EM.BusinessLogic.Merge.Tags
{
    public class GrantExpirationDateTag : DateTag
    {
        public GrantExpirationDateTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override DateTime? GetValue(params string[] parameters)
        {
            return Context.StockOption.Value.OptionExpirationDate;
        }
    }
}
