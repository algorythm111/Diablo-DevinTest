using EM.BusinessLogic.Merge.Abstractions;

namespace EM.BusinessLogic.Merge.Tags
{
    public class GrantDateWordsTag : StringTag
    {
        public GrantDateWordsTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagGroup TagGroup => TagGroup.Award;

        protected override string GetValue(params string[] parameters)
        {
            var date = Context.Award.Value.GrantDate;
            return Formatters.ConvertToWords(date);
        }
    }
}
