using EM.DTO.Documents.Enums;
using EM.Entities.Awards;

namespace EM.Entities.Documents
{
    public class DocumentPackageRecipientLinkRsAward : DOCUMENT_PKG_RCPT_LINK
    {
        public override RecipientLinkType RecipientLinkType { get { return RecipientLinkType.RsAward; } }
        public decimal RSAWARDID { get; set; }

        public virtual EMS_RS_AWARD EMS_RS_AWARD { get; set; }
    }
}
