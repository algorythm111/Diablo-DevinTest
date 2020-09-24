using EM.BusinessLogic.Documents.Enums;
using EM.Entities.Notifications;
using EM.Entities.Users;
using System;

namespace EM.Entities.Documents
{
    public partial class DOCUMENT_ENVELOPE_EVENT
    {
        public decimal DOCUMENTENVELOPEEVENTID { get; set; }
        public decimal DOCUMENTENVELOPEID { get; set; }
        public DateTimeOffset TIMESTAMP { get; set; }
        public EnvelopeEventType EnvelopeEventType { get; set; }
        public decimal? DOCUMENTENVELOPERECIPIENTID { get; set; }
        public decimal? NOTIFICATIONQUEUEID { get; set; }
        public EnvelopeMessageType? EnvelopeMessageType { get; set; }
        public string PERFORMEDBY { get; set; }
        public decimal? USERID { get; set; }
        public decimal? ROLEID { get; set; }
        public string USER_MESSAGE { get; set; }
        public EnvelopeEventStatus EnvelopeEventStatus { get; set; }

        public virtual BS__EMS_ROLE BS__EMS_ROLE { get; set; }
        public virtual BS__EMS_USER BS__EMS_USER { get; set; }
        public virtual DOCUMENT_ENVELOPE DOCUMENT_ENVELOPE { get; set; }
        public virtual DOCUMENT_ENVELOPE_MESSAGE DOCUMENT_ENVELOPE_MESSAGE { get; set; }
        public virtual DOCUMENT_ENVELOPE_RECIPIENT DOCUMENT_ENVELOPE_RECIPIENT { get; set; }
        public virtual NOTIFICATION_QUEUE NOTIFICATION_QUEUE { get; set; }
    }
}
