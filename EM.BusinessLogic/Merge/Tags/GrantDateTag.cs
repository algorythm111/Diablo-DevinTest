namespace EM.BusinessLogic.Merge.Tags
{
    public class GrantDateTag : MergeTag
    {
        public GrantDateTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override object GetValue(params string[] parameters)
        {
            var date = Context.Award.Value.GrantDate;
            var value = Format(date);
            return value;
        }
    }
}
