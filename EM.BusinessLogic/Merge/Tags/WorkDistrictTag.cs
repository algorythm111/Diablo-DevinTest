namespace EM.BusinessLogic.Merge.Tags
{
    public class WorkDistrictTag : MergeTag
    {
        public WorkDistrictTag(MergeContext mergeContext)
            : base(mergeContext, "WorkDistrict", "WorkDistrictOrRegion") { }

        public override TagClass TagClass => TagClass.EquityHolder;
        
        protected override string GetValue(params string[] parameters)
        {
            return Context.EquityHolder.Value.BusinessAddress.District;
        }
    }
}
