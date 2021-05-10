using EM.BusinessLogic.Merge.Abstractions;

namespace EM.BusinessLogic.Merge.Tags
{
    public class PostalCodeTag : StringTag
    {
        public PostalCodeTag(MergeContext mergeContext)
            : base(mergeContext, "PostalCode", "ResPostalCode") { }

        public override TagGroup TagGroup => TagGroup.EquityHolder;

        protected override string GetValue(params string[] parameters)
        {
            return Context.EquityHolder.Value.ResidentialAddress.PostalCode;
        }
    }
}
