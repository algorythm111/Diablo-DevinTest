using EM.Entities.Equityholders;
using System;

namespace EM.Entities.Documents
{
    public partial class DOCUMENT_PACKAGE_DOCUMENT
    {
        public decimal DOCUMENTPACKAGEID { get; set; }
        public decimal DOCID { get; set; }
        public decimal DOCUMENTINDEX { get; set; }
        public DateTime LASTMODDATETIME { get; set; }
        public decimal? LASTMODUSERID { get; set; }

        public virtual DOCUMENT_PACKAGE DOCUMENT_PACKAGE { get; set; }
        public virtual EMS_PARTICIPANT_DOCUMENT EMS_PARTICIPANT_DOCUMENT { get; set; }
    }
}
