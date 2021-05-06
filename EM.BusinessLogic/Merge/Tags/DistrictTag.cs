namespace EM.BusinessLogic.Merge.Tags
{
    public class DistrictTag : MergeTag
    {
        public DistrictTag(MergeContext mergeContext)
            : base(mergeContext, "District", "ResDistrict", "ResDistrictOrRegion") { }

        public override TagClass TagClass => TagClass.EquityHolder;

        protected override string GetValue(params string[] parameters)
        {
            return Context.EquityHolder.Value.ResidentialAddress.District;
        }
    }
}
