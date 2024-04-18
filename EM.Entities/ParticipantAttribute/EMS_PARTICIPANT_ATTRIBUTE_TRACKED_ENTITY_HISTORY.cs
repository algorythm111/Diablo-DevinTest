using EM.Entities.Users;
using System;

namespace EM.Entities.ParticipantAttribute
{
    /// <summary>
    /// Defined POCO class for EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_HISTORY entity type.
    /// </summary>
    public partial class EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_HISTORY
    {
        public decimal ID { get; set; }
        public decimal PARTICIPANTATTRIBUTEMAPPINGID { get; set; }
        public string PARTICIPANTATTRIBUTEVALUE { get; set; }
        public DateTime ASOFDATE { get; set; }
        public string DISABLE { get; set; }
        public string SOURCE { get; set; }

        public DateTime LASTMODDATETIME { get; set; }
        public decimal LASTMODUSERID { get; set; }

        public virtual BS__EMS_USER BS__EMS_USER { get; set; }
        public virtual EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING { get; set; }
    }
}
