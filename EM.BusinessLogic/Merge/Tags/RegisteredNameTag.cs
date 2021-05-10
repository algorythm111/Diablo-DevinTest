using EM.BusinessLogic.Merge.Abstractions;
using System;

namespace EM.BusinessLogic.Merge.Tags
{
    public class RegisteredNameTag : StringTag
    {
        public RegisteredNameTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override string GetValue(params string[] parameters)
        {
            throw new NotImplementedException();
        }
    }
}
