using EM.DTO.Documents.Enums;
using System;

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
        // Initializing ExternalId to GUID so that this step has unique value for each, otherwise database complains.
        // This value will not be committed as we do not commit unless there is a successful response from vendor
        public string ExternalId { get; set; } = Guid.NewGuid().ToString("N");
        public int SignOrder { get; set; }
        public int EnvelopeId { get; set; }
        public string VendorUrl { get; set; }

        // Properties for relating an envelope recipient back to 
        // the source for the recipient
        // This property is internal so that Entities layer cannot set it and we can keep
        // som separation of concern between envelope and package recipients. This is because 
        // it should not be read from database and used. Only keeping column in case 
        // AC changes and we need to relate back to package recipient.        
        public int? PackageRecipientId { get; internal set; }
        public RecipientLinkType? RecipientLinkType { get; set; }
        public int? EntityId { get; set; }

        public bool IsMissing { get; set; }
        public int PackageId { get; set; }
        public PackageType PackageType { get; set; }
    }
}
