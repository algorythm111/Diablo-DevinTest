namespace EM.BusinessLogic.Merge.Tags
{
    public class GrantExpirationDateTag : StringTag
    {
        public GrantExpirationDateTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override string GetValue(params string[] parameters)
        {
            var date = Context.StockOption.Value.OptionExpirationDate;
            var value = Format(date);
            return value;
        }
    }
}
