using EM.BusinessLogic.Merge.Abstractions;

namespace EM.BusinessLogic.Merge.Tags
{
    public class FixTickerSymbolTag : StringTag
    {
        public FixTickerSymbolTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagGroup TagGroup => TagGroup.Company;

        protected override string GetValue(params string[] parameters)
        {
            return Context.Company.Value.FixSettings.FixTickerSymbol;
        }
    }
}
