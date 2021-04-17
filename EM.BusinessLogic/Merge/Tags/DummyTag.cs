using System;

namespace EM.BusinessLogic.Merge.Tags
{
    public class DummyTag : MergeTag
    {
        private readonly string value;

        public DummyTag(string value, params string[] keys)
            : base(null, keys)
        {
            this.value = value;
        }

        protected override object GetValue(params string[] parameters)
        {
            return value;
        }
    }
}
