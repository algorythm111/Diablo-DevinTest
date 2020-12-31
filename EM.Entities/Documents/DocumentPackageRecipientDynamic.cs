using EM.DTO.Documents.Enums;
using System.Collections.Generic;

namespace EM.Entities.Documents
{
    public class DocumentPackageRecipientDynamic : DOCUMENT_PACKAGE_RECIPIENT
    {
        public DocumentPackageRecipientDynamic()
        {
            DOCUMENT_PKG_RCPT_LINKS = new HashSet<DOCUMENT_PKG_RCPT_LINK>();
        }
        public override RecipientType RecipientType { get { return RecipientType.Dynamic; } }
        public RecipientDynamicType RecipientDynamicType { get; set; }

        public virtual ICollection<DOCUMENT_PKG_RCPT_LINK> DOCUMENT_PKG_RCPT_LINKS { get; set; }
    }
}
