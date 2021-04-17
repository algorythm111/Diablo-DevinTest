namespace EM.BusinessLogic.Merge.Tags
{
    public class VestingStartDateTag : MergeTag
    {
        public VestingStartDateTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override object GetValue(params string[] parameters)
        {
            return Format(Context.Award.Value.VestingStartDate);
        }
    }
}
