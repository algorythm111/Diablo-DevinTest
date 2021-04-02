using System.Linq;

namespace EM.BusinessLogic.Merge.Tags
{
    public class DummyTag : MergeTag
    {
        private string value;

        public DummyTag(string key, string value)
            : base(null, key)
        {
            this.value = value;
        }

        public override string GetValue(params string[] parameters)
        {
            return value;
        }
    }
}
