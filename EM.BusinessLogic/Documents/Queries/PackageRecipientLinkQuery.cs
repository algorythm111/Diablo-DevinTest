using EM.DTO.Documents.Enums;

namespace EM.BusinessLogic.Documents.Queries
{
    public class PackageRecipientLinkQuery
    {
        public RecipientLinkType LinkType { get; set; }
        public int PackageRecipientLinkId { get; set; }
    }
}
