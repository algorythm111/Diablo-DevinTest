using EM.Entities.Documents.Enums;
using EM.Entities.Equityholders;

namespace EM.Entities.Documents
{
    public class DocumentPackageEquityHolder : DOCUMENT_PACKAGE_LINK
    {
        public override DocumentPackageLinkType DocumentPackageLinkType { get { return DocumentPackageLinkType.EquityHolder; } }
        public decimal EQUITYHOLDERID { get; set; }

        public virtual EMS_EQUITYHOLDER EMS_EQUITYHOLDER { get; set; }
    }
}
