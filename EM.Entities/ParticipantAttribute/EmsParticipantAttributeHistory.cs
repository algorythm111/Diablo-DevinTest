using EM.Entities.Users;
using System;

namespace EM.Entities.ParticipantAttribute
{
    /// <summary>
    /// Defined POCO class for EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_HISTORY entity type.
    /// </summary>
    public class EmsParticipantAttributeHistory
    {
        public decimal Id { get; set; }
        public decimal AttributeMappingId { get; set; }
        public string AttributeValue { get; set; }
        public DateTime AsOfDate { get; set; }
        public string Disable { get; set; }
        public string Source { get; set; }

        public DateTime LastModDateTime { get; set; }
        public decimal LastModUserId { get; set; }

        public virtual BS__EMS_USER BsEmsUser { get; set; }
        public virtual EmsParticipantAttributeMapping AttributeMapping { get; set; }
    }
}
