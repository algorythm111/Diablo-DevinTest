using EM.Entities.Documents.Enums;
using System;
using System.Collections.Generic;

namespace EM.Entities.Documents
{
    public abstract class DOCUMENT_PACKAGE_LINK
    {
        public decimal DOCUMENTPACKAGELINKID { get; set; }
        public decimal DOCUMENTPACKAGEID { get; set; }
        public abstract DocumentPackageLinkType DocumentPackageLinkType { get; }
        public DateTime LASTMODDATETIME { get; set; }
        public decimal? LASTMODUSERID { get; set; }

        public virtual DOCUMENT_PACKAGE DOCUMENT_PACKAGE { get; set; }
        public virtual ICollection<DOCUMENT_ENVELOPE_RECIPIENT> DOCUMENT_ENVELOPE_RECIPIENTS { get; set; }
    }
}
