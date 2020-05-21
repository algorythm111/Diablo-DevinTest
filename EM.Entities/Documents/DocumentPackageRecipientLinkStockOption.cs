using EM.Entities.Awards;
using EM.Entities.Documents.Enums;

namespace EM.Entities.Documents
{
    public class DocumentPackageRecipientLinkStockOption : DOCUMENT_PKG_RCPT_LINK
    {
        public override DocumentPackageRecipientLinkType DocumentPackageRecipientLinkType { get { return DocumentPackageRecipientLinkType.StockOption; } }
        public decimal GRANTID { get; set; }

        public virtual BS__EMS_OPTION_GRANT BS__EMS_OPTION_GRANT { get; set; }
    }
}
