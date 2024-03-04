using System;

namespace EM.Entities.ParticipantAttribute
{
    /// <summary>
    /// Defined POCO class for EMS_PARTICIPANT_ATTRIBUTE entity type.
    /// </summary>
    public class EmsParticipantAttribute
    {
        public decimal Id { get; set; }
        public decimal CompanyId { get; set; }
        public string Code { get; set; }
        public string AttributeName { get; set; }
        public string Description { get; set; }
        public string IsTracked { get; set; }
        public decimal DisplayOrder { get; set; }
        public string SecurityMatrixEnabled { get; set; }
        public DateTime LastModDateTime { get; set; }
        public decimal LastModUserId { get; set; }
    }
}
