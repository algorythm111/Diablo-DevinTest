using EM.BusinessLogic.Merge.Abstractions;

namespace EM.BusinessLogic.Merge.Tags
{
    public class DummyTag : StringTag
    {
        private readonly string value;

        public DummyTag(string value, params string[] keys)
            : base(null, keys)
        {
            this.value = value;
        }

        protected override string GetValue(params string[] parameters)
        {
            return value;
        }
    }
}
