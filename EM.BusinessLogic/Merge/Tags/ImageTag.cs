using EM.BusinessLogic.Merge.Abstractions;

namespace EM.BusinessLogic.Merge.Tags
{
    public abstract class ImageTag : MergeTag
    {
        public ImageTag(MergeContext mergeContext, params string[] keys)
            : base(mergeContext, keys)
        {
        }

        public override TagValue Resolve(params string[] parameters)
        {
            if (OverrideValue != null)
            {
                return OverrideValue;
            }

            return GetValue(parameters);
        }

        protected abstract TagValue GetValue(params string[] parameters);
    }
}
