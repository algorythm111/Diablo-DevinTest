using EM.BusinessLogic.Merge.Abstractions;

namespace EM.BusinessLogic.Merge.Tags
{
    public class DistrictTag : StringTag
    {
        public DistrictTag(MergeContext mergeContext)
            : base(mergeContext, "District", "ResDistrict", "ResDistrictOrRegion") { }

        public override TagGroup TagGroup => TagGroup.EquityHolder;

        protected override string GetValue(params string[] parameters)
        {
            return Context.EquityHolder.Value.ResidentialAddress.District;
        }
    }
}
