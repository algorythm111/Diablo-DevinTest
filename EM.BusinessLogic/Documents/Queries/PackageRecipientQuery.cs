using EM.DTO.Documents.Enums;

namespace EM.BusinessLogic.Documents.Queries
{
    public class PackageRecipientQuery
    {
        public int PackageRecipientId { get; set; }
        public int PackageId { get; set; }
        public RecipientRole RecipientRole { get; set; }
        public RecipientType RecipientType { get; set; }
        public RecipientAuth AuthType { get; set; }
        public int RecipientIndex { get; set; }
        public int SignOrder { get; set; }
    }
}
