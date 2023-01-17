using EM.DTO.Documents.Enums;

namespace EM.BusinessLogic.Documents.Queries
{
    public class DyanamicPackageRecipientQuery : PackageRecipientQuery
    {
        public RecipientDynamicType? LinkedType { get; set; }
        public int? BeneficiaryLookupId { get; set; }
    }
}
