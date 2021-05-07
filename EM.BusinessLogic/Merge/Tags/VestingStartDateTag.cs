namespace EM.BusinessLogic.Merge.Tags
{
    public class VestingStartDateTag : MergeTag
    {
        public VestingStartDateTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagGroup TagGroup => TagGroup.Award;

        protected override string GetValue(params string[] parameters)
        {
            return Format(Context.Award.Value.VestingStartDate);
        }
    }
}
