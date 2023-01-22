using EM.DTO.Documents.Enums;
using EM.DTO.Equityholders;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;

namespace EM.DTO.Documents
{
    public class LinkedRecipientEnvelopeDTO
    {
        public virtual int? EnvelopeId { get; set; }
        public virtual int EntityId { get; set; }
        public virtual string EnvelopeCode { get; set; }
        public virtual string EquityHolderCode { get; set; }
        public virtual int? EquityHolderId { get; set; }
        public virtual string DisplayName { get; set; }
        public virtual string FirstName { get; set; }
        public virtual string MiddleName { get; set; }
        public virtual string LastName { get; set; }
        public virtual string Email { get; set; }
        public virtual string SmsPhone { get; set; }
        
        [JsonConverter(typeof(StringEnumConverter))]
        public virtual EnvelopeStatus Status { get; set; }
        
        [JsonConverter(typeof(StringEnumConverter))]
        public virtual QueueStatus? QueueStatus { get; set; }
        
        public virtual DateTimeOffset? StatusDate { get; set; }
        
        [JsonConverter(typeof(StringEnumConverter))]
        public virtual RecipientLinkType? LinkType { get; set; }

        public IList<EquityHolderBeneficiaryDTO> Beneficiaries { get; set; }
    }
}
