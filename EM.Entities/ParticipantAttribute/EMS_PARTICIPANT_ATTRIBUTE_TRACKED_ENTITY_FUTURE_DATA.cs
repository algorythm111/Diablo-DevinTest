using EM.Entities.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.ParticipantAttribute
{
    public class EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA
    {
        public decimal ID { get; set; }
        public decimal PARTICIPANTATTRIBUTEMAPPINGID { get; set; }
        public string PARTICIPANTATTRIBUTEVALUE { get; set; }
        public DateTime ASOFDATE { get; set; }
        public string SOURCE { get; set; }

        public DateTime LASTMODDATETIME { get; set; }
        public decimal? LASTMODUSERID { get; set; }

        public virtual BS__EMS_USER BS__EMS_USER { get; set; }
        public virtual EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING { get; set; }
    }
}
