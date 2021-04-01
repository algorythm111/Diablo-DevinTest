using System;

namespace EM.BusinessLogic.Merge.Tags
{
    public class EnvelopeCodeTag : MergeTag
    {
        public EnvelopeCodeTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override string GetValue(params string[] parameters)
        {
            throw new NotImplementedException();
        }
    }
}
