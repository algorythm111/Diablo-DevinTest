using EM.Entities.Documents.Enums;
using System;
using System.Collections.Generic;

namespace EM.Entities.Documents
{
    public abstract class DOCUMENT_PKG_RCPT_LINK
    {
        public decimal DOCUMENTPKGRCPTLINKID { get; set; }
        public decimal DOCUMENTPACKAGERECIPIENTID { get; set; }
        public abstract DocumentPackageRecipientLinkType DocumentPackageRecipientLinkType { get; }
        public DateTime LASTMODDATETIME { get; set; }
        public decimal? LASTMODUSERID { get; set; }

        public virtual DocumentPackageRecipientDynamic DocumentPackageRecipentDynamic { get; set; }
        public virtual ICollection<DOCUMENT_ENVELOPE_RECIPIENT> DOCUMENT_ENVELOPE_RECIPIENTS { get; set; }
    }
}
