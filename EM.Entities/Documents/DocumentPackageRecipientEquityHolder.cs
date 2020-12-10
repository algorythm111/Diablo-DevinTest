using EM.DTO.Documents.Enums;
using EM.Entities.Equityholders;

namespace EM.Entities.Documents
{
    public class DocumentPackageRecipientEquityHolder : DOCUMENT_PACKAGE_RECIPIENT
    {
        public override RecipientType RecipientType { get { return RecipientType.EquityHolder; } }
        public decimal EQUITYHOLDERID { get; set; }

        public virtual EMS_EQUITYHOLDER EMS_EQUITYHOLDER { get; set; }
    }
}
