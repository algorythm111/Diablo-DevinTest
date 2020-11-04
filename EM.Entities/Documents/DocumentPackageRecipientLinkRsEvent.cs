using EM.BusinessLogic.Documents.Enums;
using EM.Entities.Awards;
using EM.Entities.Taxes;

namespace EM.Entities.Documents
{
    public class DocumentPackageRecipientLinkRsEvent : DOCUMENT_PKG_RCPT_LINK
    {
        public override RecipientLinkType RecipientLinkType { get { return RecipientLinkType.RsEvent; } }
        public decimal RSTAXABLEEVENTID { get; set; }

        public virtual EMS_RS_TAXABLE_EVENT EMS_RS_TAXABLE_EVENT { get; set; }
    }
}
