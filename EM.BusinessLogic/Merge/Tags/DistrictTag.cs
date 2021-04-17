namespace EM.BusinessLogic.Merge.Tags
{
    public class DistrictTag : MergeTag
    {
        public DistrictTag(MergeContext mergeContext)
            : base(mergeContext, "District", "ResDistrict", "ResDistrictOrRegion") { }

        protected override object GetValue(params string[] parameters)
        {
            return Context.EquityHolder.Value.ResidentialAddress.District;
        }
    }
}
