using System;

namespace EM.BusinessLogic.Merge.Tags
{
    public class RegisteredNameTag : MergeTag
    {
        public RegisteredNameTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override object GetValue(params string[] parameters)
        {
            throw new NotImplementedException();
        }
    }
}
