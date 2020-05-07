using EM.Entities.Documents.Enums;
using EM.Entities.Plans;

namespace EM.Entities.Documents
{
    public class DocumentPackageLinkPlan : DOCUMENT_PACKAGE_LINK
    {
        public override DocumentPackageLinkType DocumentPackageLinkType { get { return DocumentPackageLinkType.Plan; } }
        public decimal STOCKOPTIONPLANID { get; set; }

        public virtual BS__EMS_STOCK_OPTION_PLAN BS__EMS_STOCK_OPTION_PLAN { get; set; }
    }
}
