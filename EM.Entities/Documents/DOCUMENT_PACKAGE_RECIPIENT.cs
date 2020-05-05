using EM.Entities.Documents.Enums;
using EM.Entities.Equityholders;
using EM.Entities.Lookups;
using EM.Entities.Users;
using System;

namespace EM.Entities.Documents
{
    public partial class DOCUMENT_PACKAGE_RECIPIENT
    {
        public decimal DOCUMENTPACKAGERECIPIENTID { get; set; }
        public decimal DOCUMENTPACKAGEID { get; set; }
        public decimal ORDINAL { get; set; }
        public DocumentRecipientType DOCUMENTRECIPIENTTYPEID { get; set; }
        public DocumentRecipientRole DOCUMENTRECIPIENTROLEID { get; set; }
        public DocumentRecipientAuth DOCUMENTRECIPIENTAUTHID { get; set; }
        public DateTime LASTMODDATETIME { get; set; }
        public decimal? LASTMODUSERID { get; set; }
        public decimal? EQUITYHOLDERID { get; set; }
        public decimal? CONTACTINFOID { get; set; }
        public decimal? DISTRIBUTIONGROUPID { get; set; }

        public virtual DOCUMENT_PACKAGE DOCUMENT_PACKAGE { get; set; }
        public virtual EMS_EQUITYHOLDER EMS_EQUITYHOLDER { get; set; }
        public virtual BS__EMS_CONTACT_INFO BS__EMS_CONTACT_INFO { get; set; }
        public virtual BS__LOOKUP_VALUE BS__LOOKUP_VALUE_DistributionGroup { get; set; }
    }
}
