using EM.Entities.Awards;
using EM.Entities.Documents.Enums;

namespace EM.Entities.Documents
{
    public class DocumentPackageRecipientLinkRsAward : DOCUMENT_PKG_RCPT_LINK
    {
        public override DocumentPackageRecipientLinkType DocumentPackageRecipientLinkType { get { return DocumentPackageRecipientLinkType.RsAward; } }
        public decimal RSAWARDID { get; set; }

        public virtual EMS_RS_AWARD EMS_RS_AWARD { get; set; }
    }
}
