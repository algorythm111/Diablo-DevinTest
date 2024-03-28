using EM.Entities.Companies;
using EM.Entities.Equityholders;
using EM.Entities.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.ParticipantAttribute
{
    /// <summary>
    /// Defined POCO class for EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING entity type.
    /// </summary>
    [Table("EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING")]
    public class EmsParticipantAttributeMapping
    {
        public decimal Id { get; set; }
        public decimal CompanyId { get; set; }
        [Column("EQUITYHOLDERID")]
        public decimal EquityHolderId { get; set; }
        [Column("PARTICIPANTATTRIBUTEID")]
        public decimal AttributeId { get; set; }
        [Column("PARTICIPANTATTRIBUTEVALUE")]
        public string AttributeValue { get; set; }
        [Column("ASOFDATE")]
        public DateTime? AsOfDate { get; set; }
        [Column("DISABLE")]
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
