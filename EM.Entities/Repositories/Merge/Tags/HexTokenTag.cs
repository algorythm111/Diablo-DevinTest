using System;

namespace EM.Entities.Repositories.Merge.Tags
{
    public class HexToken : MergeTag
    {
        public HexToken(MergeContext mergeContext)
            : base(mergeContext) { }

        public override string GetValue(params string[] parameters)
        {
            throw new NotImplementedException();
        }
    }
}
