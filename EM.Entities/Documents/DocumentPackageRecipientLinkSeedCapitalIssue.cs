using EM.DTO.Documents.Enums;
using EM.Entities.Securities;

namespace EM.Entities.Documents
{
    public class DocumentPackageRecipientLinkSeedCapitalIssue : DOCUMENT_PKG_RCPT_LINK
    {
        public override RecipientLinkType RecipientLinkType { get { return RecipientLinkType.SeedCapitalIssue; } }
        public decimal SEEDCAPITALISSUANCEID { get; set; }

        public virtual EMS_SEEDCAPITAL_SECURITY_ISSUE EMS_SEEDCAPITAL_SECURITY_ISSUE { get; set; }
    }
}
