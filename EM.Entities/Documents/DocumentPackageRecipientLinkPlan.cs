using EM.Entities.Documents.Enums;
using EM.Entities.Plans;

namespace EM.Entities.Documents
{
    public class DocumentPackageRecipientLinkPlan : DOCUMENT_PKG_RCPT_LINK
    {
        public override DocumentPackageRecipientLinkType DocumentPackageRecipientLinkType { get { return DocumentPackageRecipientLinkType.Plan; } }
        public decimal STOCKOPTIONPLANID { get; set; }

        public virtual BS__EMS_STOCK_OPTION_PLAN BS__EMS_STOCK_OPTION_PLAN { get; set; }
    }
}
