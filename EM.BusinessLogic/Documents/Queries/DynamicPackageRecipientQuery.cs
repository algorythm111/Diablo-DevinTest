using EM.DTO.Documents.Enums;

namespace EM.BusinessLogic.Documents.Queries
{
    public class DynamicPackageRecipientQuery : PackageRecipientQuery
    {
        public RecipientDynamicType? LinkedType { get; set; }
        public int? BeneficiaryLookupId { get; set; }
        public bool IsOptional { get; set; }
    }
}
