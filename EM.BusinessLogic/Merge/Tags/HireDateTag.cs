using EM.BusinessLogic.Merge.Abstractions;
using System;

namespace EM.BusinessLogic.Merge.Tags
{
    public class HireDateTag : DateTag
    {
        public HireDateTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagGroup TagGroup => TagGroup.EquityHolder;

        protected override DateTime? GetValue(params string[] parameters)
        {
            var date = Context.EquityHolder.Value.EquityHolderCompanyInfo.HireDate;
            return date;
        }
    }
}
