using EM.DTO.Documents.Enums;

namespace EM.BusinessLogic.Documents.Queries
{
    public class PackageEnvelopeRecipientQuery
    {
        public RecipientRole RecipientRole { get; set; }
        public RecipientType RecipientType { get; set; }
        public RecipientAuth AuthType { get; set; }
        public int RecipientIndex { get; set; }
        public int SignOrder { get; set; }
        public int EntityId { get; set; }
        public RecipientLinkType RecipientLinkType { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public RecipientStatus Status { get; set; }
    }
}
