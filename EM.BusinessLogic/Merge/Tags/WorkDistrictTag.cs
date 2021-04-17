namespace EM.BusinessLogic.Merge.Tags
{
    public class WorkDistrictTag : MergeTag
    {
        public WorkDistrictTag(MergeContext mergeContext)
            : base(mergeContext, "WorkDistrict", "WorkDistrictOrRegion") { }

        protected override object GetValue(params string[] parameters)
        {
            return Context.EquityHolder.Value.BusinessAddress.District;
        }
    }
}
