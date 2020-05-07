using EM.Entities.Awards;
using EM.Entities.Documents.Enums;

namespace EM.Entities.Documents
{
    public class DocumentPackageLinkRsAward : DOCUMENT_PACKAGE_LINK
    {
        public override DocumentPackageLinkType DocumentPackageLinkType { get { return DocumentPackageLinkType.RsAward; } }
        public decimal RSAWARDID { get; set; }

        public virtual EMS_RS_AWARD EMS_RS_AWARD { get; set; }
    }
}
