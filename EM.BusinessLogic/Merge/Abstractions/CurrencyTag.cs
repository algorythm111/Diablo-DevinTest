namespace EM.BusinessLogic.Merge.Abstractions
{
    public abstract class CurrencyTag : MergeTag
    {
        public CurrencyTag(MergeContext mergeContext, params string[] keys)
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
                var currenySymbol = Context.CurrencySymbol.Value;
                var text = Formatters.FormatCurrency(value.Value, currenySymbol);
                return new TagValue(text);
            }

            return TagValue.Null;
        }

        protected abstract decimal? GetValue(params string[] parameters);
    }
}
