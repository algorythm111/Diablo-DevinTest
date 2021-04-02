using System;

namespace EM.BusinessLogic.Merge.Tags
{
    public class HexTokenTag : MergeTag
    {
        public HexTokenTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override string GetValue(params string[] parameters)
        {
            throw new NotImplementedException();
        }
    }
}
