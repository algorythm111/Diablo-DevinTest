using System;

namespace EM.BusinessLogic.Merge.Tags
{
    public class DigitTokenTag : MergeTag
    {
        public DigitTokenTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override string GetValue(params string[] parameters)
        {
            throw new NotImplementedException();
        }
    }
}
