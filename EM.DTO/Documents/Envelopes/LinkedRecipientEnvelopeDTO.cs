using System;

namespace EM.DTO.Documents
{
    public class LinkedRecipientEnvelopeDTO
    {
        public virtual int? EnvelopeId { get; set; }
        public virtual int EntityId { get; set; }
        public virtual string EnvelopeCode { get; set; }
        public virtual string EquityHolderCode { get; set; }
        public virtual string DisplayName { get; set; }
        public virtual string FirstName { get; set; }
        public virtual string MiddleName { get; set; }
        public virtual string LastName { get; set; }
        public virtual string Status { get; set; }
        public virtual DateTimeOffset? StatusDate { get; set; }
        public virtual string LinkType { get; set; }
    }
}
