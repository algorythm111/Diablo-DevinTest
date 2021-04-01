namespace EM.Entities.Repositories.Merge.Tags
{
    public class FixTickerSymbolTag : MergeTag
    {
        public FixTickerSymbolTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override string GetValue(params string[] parameters)
        {
            return Context.Company.Value.FixSettings.FixTickerSymbol;
        }
    }
}
