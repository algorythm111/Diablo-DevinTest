using EM.BusinessLogic.Documents.Enums;
using EM.Entities.Awards;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Documents
{
    public class DocumentPackageRecipientLinkPIURepurchase : DOCUMENT_PKG_RCPT_LINK
    {
        public override RecipientLinkType RecipientLinkType { get; } = RecipientLinkType.PIURepurchase;

        public decimal STOCKREPURCHASEID { get; set; }
        public EMS_STOCK_REPURCHASE EMS_STOCK_REPURCHASE { get; set; }
    }
}
