namespace EM.BusinessLogic.Merge.Abstractions
{
    public abstract class StringTag : MergeTag
    {
        public StringTag(MergeContext mergeContext, params string[] keys)
            : base(mergeContext, keys)
        {
        }

        public override TagValue Resolve(params string[] parameters)
        {
            var value = GetValue(parameters);

            return new TagValue(value);
        }

        protected abstract string GetValue(params string[] parameters);
    }
}
