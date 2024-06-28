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
    public partial class EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING
    {
        public decimal ID { get; set; }
        public decimal COMPANYID { get; set; }
        public decimal EQUITYHOLDERID { get; set; }
        public decimal PARTICIPANTATTRIBUTEID { get; set; }
        public string PARTICIPANTATTRIBUTEVALUE { get; set; }
        public DateTime? ASOFDATE { get; set; }
        public string DISABLE { get; set; }
        public string SOURCE { get; set; }

        public DateTime LASTMODDATETIME { get; set; }
        public decimal? LASTMODUSERID { get; set; }

        public EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING()
        {
            EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_HISTORIES = new HashSet<EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_HISTORY>();
            EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA = new HashSet<EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA>();
        }
        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }
        public virtual EMS_EQUITYHOLDER EMS_EQUITYHOLDER { get; set; }
        public virtual EMS_PARTICIPANT_ATTRIBUTE EMS_PARTICIPANT_ATTRIBUTE { get; set; }
        [ForeignKey("LASTMODUSERID")]
        public virtual BS__EMS_USER BS__EMS_USER { get; set; }
        public virtual ICollection<EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_HISTORY> EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_HISTORIES { get; set; }
        public virtual ICollection<EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA> EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA { get; set; }
    }
}
