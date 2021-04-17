namespace EM.BusinessLogic.Merge.Tags
{
    public class GrantDateWordsTag : MergeTag
    {
        public GrantDateWordsTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override object GetValue(params string[] parameters)
        {
            var date = Context.Award.Value.GrantDate;
            return new ToWordsConverter().Convert(date);
        }
    }
}
