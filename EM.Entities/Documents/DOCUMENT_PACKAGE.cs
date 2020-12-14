using EM.DTO.Documents.Enums;
using EM.Entities.Companies;
using System;
using System.Collections.Generic;

namespace EM.Entities.Documents
{
    public abstract class DOCUMENT_PACKAGE
    {
        public decimal DOCUMENTPACKAGEID { get; set; }
        public decimal COMPANYID { get; set; }
        public abstract PackageType PackageType { get; }
        public string NAME { get; set; }
        public string DESCRIPTION { get; set; }
        public string ISDELETED { get; set; }
        public DateTime LASTMODDATETIME { get; set; }
        public decimal? LASTMODUSERID { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }
        public virtual ICollection<DOCUMENT_ENVELOPE> DOCUMENT_ENVELOPES { get; set; }
        public virtual ICollection<DOCUMENT_PACKAGE_DOCUMENT> DOCUMENT_PACKAGE_DOCUMENTS { get; set; }
        public virtual ICollection<DOCUMENT_PACKAGE_RECIPIENT> DOCUMENT_PACKAGE_RECIPIENTS { get; set; }
    }
}
