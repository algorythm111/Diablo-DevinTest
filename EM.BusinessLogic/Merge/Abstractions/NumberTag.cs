namespace EM.BusinessLogic.Merge.Abstractions
{
    public abstract class NumberTag : MergeTag
    {
        public NumberTag(MergeContext mergeContext, params string[] keys)
            : base(mergeContext, keys)
        {
        }

        public override TagValue Resolve(params string[] parameters)
        {
            if (OverrideValue != null)
            {
                return OverrideValue;
            }

            var value = GetValue(parameters);

            if (value.HasValue)
            {
                var text = Formatters.FormatNumber(value.Value);
                return new TagValue(text);
            }

            return TagValue.Null;
        }

        protected abstract decimal? GetValue(params string[] parameters);
    }
}
