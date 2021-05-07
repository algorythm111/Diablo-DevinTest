namespace EM.BusinessLogic.Merge.Tags
{
    public class GrantExpirationDateTag : MergeTag
    {
        public GrantExpirationDateTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagGroup TagGroup => TagGroup.Award;

        protected override string GetValue(params string[] parameters)
        {
            var date = Context.StockOption.Value.OptionExpirationDate;
            var value = Format(date);
            return value;
        }
    }
}
