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
            if (OverrideValue != null)
            {
                return OverrideValue;
            }

            var value = GetValue(parameters);

            return new TagValue(value);
        }

        /// <summary>
        /// Overrides tag value with given value. Removes the override when value is null.
        /// </summary>
        /// <param name="value"></param>
        public void Override(string value)
        {
            OverrideValue = value == null ? null : new TagValue(value);
        }

        protected abstract string GetValue(params string[] parameters);
    }
}
