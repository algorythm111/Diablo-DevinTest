using EM.BusinessLogic.Merge.Abstractions;

namespace EM.BusinessLogic.Merge.Tags
{
    public class WorkDistrictTag : StringTag
    {
        public WorkDistrictTag(MergeContext mergeContext)
            : base(mergeContext, "WorkDistrict", "WorkDistrictOrRegion") { }

        public override TagGroup TagGroup => TagGroup.EquityHolder;
        
        protected override string GetValue(params string[] parameters)
        {
            return Context.EquityHolder.Value.BusinessAddress.District;
        }
    }
}
