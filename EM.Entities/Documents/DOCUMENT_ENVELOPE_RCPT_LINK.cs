using EM.Entities.Documents.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Documents
{
    public class DOCUMENT_ENVELOPE_RCPT_LINK
    {
        public virtual decimal DOCUMENTENVELOPERCPTLINKID { get; set; }
        public virtual decimal DOCUMENTENVELOPERECIPIENTID { get; set; }
        public virtual decimal DOCUMENTPACKAGERECIPIENTID { get; set; }
        public virtual DocumentRecipientLinkType DocumentRecipientLinkType { get; set; }
        public virtual decimal ENTITYLINKID { get; set; }

        public virtual DOCUMENT_ENVELOPE_RECIPIENT DOCUMENT_ENVELOPE_RECIPIENT { get; set; }
        public virtual DOCUMENT_PACKAGE_RECIPIENT DOCUMENT_PACKAGE_RECIPIENT { get; set; }
    }
}
