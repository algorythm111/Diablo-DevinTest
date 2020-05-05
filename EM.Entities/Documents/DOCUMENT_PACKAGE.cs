using EM.Entities.Companies;
using EM.Entities.Documents.Enums;
using EM.Entities.Lookups;
using System;
using System.Collections.Generic;

namespace EM.Entities.Documents
{
    public partial class DOCUMENT_PACKAGE
    {
        public decimal DOCUMENTPACKAGEID { get; set; }
        public decimal COMPANYID { get; set; }
        public DocumentPackageType DOCUMENTPACKAGETYPEID { get; set; }
        public string NAME { get; set; }
        public string DESCRIPTION { get; set; }
        public DateTime LASTMODDATETIME { get; set; }
        public decimal? LASTMODUSERID { get; set; }
        public decimal? GRANTPACKAGECODEID { get; set; }
        public decimal? EXERCISEPACKAGECODEID { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }
        public virtual BS__LOOKUP_VALUE BS__LOOKUP_VALUE_GrantPackageCode { get; set; }
        public virtual BS__LOOKUP_VALUE BS__LOOKUP_VALUE_ExercisePackageCode { get; set; }
        public virtual ICollection<DOCUMENT_ENVELOPE> DOCUMENT_ENVELOPES { get; set; }
        public virtual ICollection<DOCUMENT_PACKAGE_DOCUMENT> DOCUMENT_PACKAGE_DOCUMENTS { get; set; }
        public virtual ICollection<DOCUMENT_PACKAGE_LINK> DOCUMENT_PACKAGE_LINKS { get; set; }
        public virtual ICollection<DOCUMENT_PACKAGE_RECIPIENT> DOCUMENT_PACKAGE_RECIPIENTS { get; set; }
    }
}
