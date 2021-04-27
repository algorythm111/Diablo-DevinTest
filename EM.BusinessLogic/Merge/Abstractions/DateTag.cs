using System;

namespace EM.BusinessLogic.Merge.Abstractions
{
    public abstract class DateTag : MergeTag
    {
        public DateTag(MergeContext mergeContext, params string[] keys)
            : base(mergeContext, keys)
        {
        }

        public override TagValue Resolve(params string[] parameters)
        {
            if (OverrideValue != null)
            {
                return OverrideValue;
            }

            var dateTime = GetValue(parameters);

            if (dateTime.HasValue)
            {
                var dateFormat = Context.Company.Value?.DateFormat;
                var text = Formatters.FormatDate(dateTime.Value, dateFormat);
                return new TagValue(text);
            }

            return TagValue.Null;
        }

        protected abstract DateTime? GetValue(params string[] parameters);
    }
}
