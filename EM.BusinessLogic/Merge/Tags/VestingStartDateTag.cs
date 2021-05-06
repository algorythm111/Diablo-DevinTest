namespace EM.BusinessLogic.Merge.Tags
{
    public class VestingStartDateTag : MergeTag
    {
        public VestingStartDateTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagClass TagClass => TagClass.Award;

        protected override string GetValue(params string[] parameters)
        {
            return Format(Context.Award.Value.VestingStartDate);
        }
    }
}
