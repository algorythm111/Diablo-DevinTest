using EM.BusinessLogic.Merge.Abstractions;

namespace EM.BusinessLogic.Merge
{
    public class MergeToken
    {
        public MergeTag MergeTag { get; }
        public string[] Parameters { get; }
        public string DefaultValue { get; }

        public MergeToken(MergeTag mergeTag, string defaultValue, params string[] parameters)
        {
            this.MergeTag = mergeTag;
            this.Parameters = parameters;
            this.DefaultValue = defaultValue;
        }
    }
}
