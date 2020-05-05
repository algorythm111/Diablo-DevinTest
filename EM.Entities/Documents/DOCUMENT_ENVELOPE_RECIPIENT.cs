using EM.Entities.Documents.Enums;
using EM.Entities.Equityholders;
using EM.Entities.Lookups;
using EM.Entities.Users;
using System;

namespace EM.Entities.Documents
{
    public partial class DOCUMENT_ENVELOPE_RECIPIENT
    {
        public decimal DOCUMENTENVELOPERECIPIENTID { get; set; }
        public string EXTERNALID { get; set; }
        public decimal DOCUMENTENVELOPEID { get; set; }
        public decimal ORDINAL { get; set; }
        public DocumentEnvelopeRecipientStatus DOCUMENTENVELOPERCPTSTATUSID { get; set; }
        public DateTime STATUSLASTMODDATETIME { get; set; }
        public DocumentRecipientType DOCUMENTRECIPIENTTYPEID { get; set; }
        public DocumentRecipientRole DOCUMENTRECIPIENTROLEID { get; set; }
        public DocumentRecipientAuth DOCUMENTRECIPIENTAUTHID { get; set; }
        public string FIRSTNAME { get; set; }
        public string LASTNAME { get; set; }
        public string EMAIL { get; set; }
        public string SMSPHONE { get; set; }
        public decimal? EQUITYHOLDERID { get; set; }
        public decimal? CONTACTINFOID { get; set; }
        public decimal? DISTRIBUTIONGROUPID { get; set; }

        public virtual DOCUMENT_ENVELOPE DOCUMENT_ENVELOPE { get; set; }
        public virtual EMS_EQUITYHOLDER EMS_EQUITYHOLDER { get; set; }
        public virtual BS__EMS_CONTACT_INFO BS__EMS_CONTACT_INFO { get; set; }
        public virtual BS__LOOKUP_VALUE BS__LOOKUP_VALUE_DistributionGroup { get; set; }

    }
}
