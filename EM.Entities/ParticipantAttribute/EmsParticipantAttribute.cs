using EM.Entities.Companies;
using EM.Entities.Users;
using System;
using System.Collections.Generic;

namespace EM.Entities.ParticipantAttribute
{
    /// <summary>
    /// Defined POCO class for EMS_PARTICIPANT_ATTRIBUTE entity type.
    /// </summary>
    public class EmsParticipantAttribute
    {
        public decimal Id { get; set; }
        public decimal CompanyId { get; set; }
        public string AttributeName { get; set; }
        public string Description { get; set; }
        public string IsTracked { get; set; }
        public decimal DisplayOrder { get; set; }
        public string SecurityMatrixEnabled { get; set; }
        public string Disable { get; set; }
        public string Source { get; set; }

        public DateTime LastModDateTime { get; set; }
        public decimal LastModUserId { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }
        public virtual BS__EMS_USER BS__EMS_USER { get; set; }
        public virtual ICollection<EmsParticipantAttributeMapping> EmsParticipantAttributeMapping { get; set; }
    }
}
