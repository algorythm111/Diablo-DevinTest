namespace EM.BusinessLogic.Merge.Tags
{
    public class GrantExpirationDateTag : MergeTag
    {
        public GrantExpirationDateTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override object GetValue(params string[] parameters)
        {
            var date = Context.StockOption.Value.OptionExpirationDate;
            var value = Format(date);
            return value;
        }
    }
}
