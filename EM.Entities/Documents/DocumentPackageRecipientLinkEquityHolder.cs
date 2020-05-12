using EM.Entities.Documents.Enums;
using EM.Entities.Equityholders;

namespace EM.Entities.Documents
{
    public class DocumentPackageRecipientLinkEquityHolder : DOCUMENT_PKG_RCPT_LINK
    {
        public override DocumentPackageRecipientLinkType DocumentPackageRecipientLinkType { get { return DocumentPackageRecipientLinkType.EquityHolder; } }
        public decimal EQUITYHOLDERID { get; set; }

        public virtual EMS_EQUITYHOLDER EMS_EQUITYHOLDER { get; set; }
    }
}
