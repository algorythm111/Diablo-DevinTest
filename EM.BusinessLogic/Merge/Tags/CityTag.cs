using EM.BusinessLogic.Merge.Abstractions;

namespace EM.BusinessLogic.Merge.Tags
{
    public class CityTag : StringTag
    {
        public CityTag(MergeContext mergeContext)
            : base(mergeContext, "City", "ResCity") { }

        protected override string GetValue(params string[] parameters)
        {
            return Context.EquityHolder.Value.ResidentialAddress.City;
        }
    }
}
