namespace EM.BusinessLogic.Merge.Tags
{
    public class VestingStartDateTag : StringTag
    {
        public VestingStartDateTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override string GetValue(params string[] parameters)
        {
            return Format(Context.Award.Value.VestingStartDate);
        }
    }
}
