using System;

namespace EM.BusinessLogic.Merge.Tags
{
    public class IssuerCorporationTag : MergeTag
    {
        public IssuerCorporationTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override string GetValue(params string[] parameters)
        {
            throw new NotImplementedException();
        }
    }
}
