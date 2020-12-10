using EM.DTO.Documents.Enums;
using EM.Entities.Awards;

namespace EM.Entities.Documents
{
    public class DocumentPackageRecipientLinkPIURepurchase : DOCUMENT_PKG_RCPT_LINK
    {
        public override RecipientLinkType RecipientLinkType { get; } = RecipientLinkType.PIURepurchase;

        public decimal STOCKREPURCHASEID { get; set; }
        public EMS_STOCK_REPURCHASE EMS_STOCK_REPURCHASE { get; set; }
    }
}
