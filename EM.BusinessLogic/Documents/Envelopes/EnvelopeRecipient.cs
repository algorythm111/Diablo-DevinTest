using EM.BusinessLogic.Documents.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Documents.Envelopes
{
    public class EnvelopeRecipient
    {
        public string ExternalId { get; set; }
        public int Ordinal { get; set; }
        public EnvelopeRecipientStatus Status { get; set; }
        public RecipientType Type { get; set; }
        public RecipientRole Role { get; set; }
        public RecipientAuth Auth { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string SmsPhone { get; set; }
        public int EquityHolderId { get; set; }
        public string Email { get; set; }
    }
}
