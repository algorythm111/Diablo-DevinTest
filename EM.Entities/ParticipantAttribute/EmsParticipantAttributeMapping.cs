using EM.Entities.Companies;
using EM.Entities.Equityholders;
using EM.Entities.Users;
using System;
using System.Collections.Generic;

namespace EM.Entities.ParticipantAttribute
{
    /// <summary>
    /// Defined POCO class for EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING entity type.
    /// </summary>
    public class EmsParticipantAttributeMapping
    {
        public decimal Id { get; set; }
        public decimal CompanyId { get; set; }
        public decimal EquityHolderId { get; set; }
        public decimal AttributeId { get; set; }
        public string AttributeValue { get; set; }
        public DateTime? AsOfDate { get; set; }
        public string Disable { get; set; }
        public string Source { get; set; }

        public DateTime LastModDateTime { get; set; }
        public decimal LastModUserId { get; set; }

        public virtual BS__EMS_COMPANY BsEmsCompany { get; set; }
        public virtual EMS_EQUITYHOLDER EmsEquityHolder { get; set; }
        public virtual EmsParticipantAttribute EmsParticipantAttribute { get; set; }
        public virtual BS__EMS_USER BsEmsUser { get; set; }
        public virtual ICollection<EmsParticipantAttributeHistory> AttributeHistories { get; set; }
    }
}
