using EM.BusinessLogic.Merge.Abstractions;
using System.Linq;

namespace EM.BusinessLogic.Merge.Tags
{
    public class IssuerCorporationTag : StringTag
    {
        public IssuerCorporationTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagGroup TagGroup => TagGroup.Company;

        protected override string GetValue(params string[] parameters)
        {
            var company = Context.Company.Value;

            var lines = new[]
            {
                company.CompanyName,
                company.CompanyAddress.AddressLine1,
                company.CompanyAddress.AddressLine2,
                company.CompanyAddress.City,
                company.CompanyAddress.State,
                company.CompanyAddress.PostalCode,
                company.CompanyAddress.Country,
            }.Where(x => !string.IsNullOrWhiteSpace(x));

            return string.Join(", ", lines);
        }
    }
}