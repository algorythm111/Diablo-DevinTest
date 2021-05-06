namespace EM.BusinessLogic.Merge.Tags
{
    public class GrantDateTag : MergeTag
    {
        public GrantDateTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagClass TagClass => TagClass.Award;

        protected override string GetValue(params string[] parameters)
        {
            var date = Context.Award.Value.GrantDate;
            var value = Format(date);
            return value;
        }
    }
}
