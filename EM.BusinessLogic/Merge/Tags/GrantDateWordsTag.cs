namespace EM.BusinessLogic.Merge.Tags
{
    public class GrantDateWordsTag : MergeTag
    {
        public GrantDateWordsTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagClass TagClass => TagClass.Award;

        protected override string GetValue(params string[] parameters)
        {
            var date = Context.Award.Value.GrantDate;
            return new ToWordsConverter().Convert(date);
        }
    }
}
