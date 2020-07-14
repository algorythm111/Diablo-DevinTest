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
        public int Id { get; set; }
        public RecipientStatus RecipientStatus { get; set; }
        public RecipientAuth RecipientAuth { get; set; }
        public RecipientRole RecipientRole { get; set; }
        public RecipientType RecipientType { get; set; }
        public string Email { get; set; }
        public string SmsPhone { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int RecipientIndex { get; set; }
        public string ExternalId { get; set; }
        public int SignOrder { get; set; }
        public int EnvelopeId { get; set; }
        public string VendorUrl { get; set; }

        // Properties for relating an envelope recipient back to 
        // the source for the recipient
        public int? PackageRecipientId { get; set; }
        public RecipientLinkType? RecipientLinkType { get; set; }
        public int? EntityId { get; set; }
    }
}
