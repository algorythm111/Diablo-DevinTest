using EM.Entities.Documents.Enums;
using EM.Entities.Equityholders;

namespace EM.Entities.Documents
{
    public class DocumentPackageRecipientEquityHolder : DOCUMENT_PACKAGE_RECIPIENT
    {
        public override DocumentRecipientType DocumentRecipientType { get { return DocumentRecipientType.EquityHolder; } }
        public decimal EQUITYHOLDERID { get; set; }

        public virtual EMS_EQUITYHOLDER EMS_EQUITYHOLDER { get; set; }
    }
}
