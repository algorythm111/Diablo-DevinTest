using System;
using System.Collections.Generic;
using EM.Entities.Companies;
using EM.Entities.Users;

namespace EM.Entities.ParticipantAttribute
{
    /// <summary>
    /// Defined POCO class for EMS_PARTICIPANT_ATTRIBUTE entity type.
    /// </summary>
    public partial class EMS_PARTICIPANT_ATTRIBUTE
    {
        public decimal ID { get; set; }
        public decimal COMPANYID { get; set; }
        public string ATTRIBUTENAME { get; set; }
        public string DESCRIPTION { get; set; }
        public string ISTRACKED { get; set; }
        public decimal DISPLAYORDER { get; set; }
        public string SECURITYMATRIXENABLED { get; set; }
        public string DISABLE { get; set; }
        public string SOURCE { get; set; }

        public DateTime LASTMODDATETIME { get; set; }
        public decimal? LASTMODUSERID { get; set; }

        public EMS_PARTICIPANT_ATTRIBUTE()
        {
            EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPINGS = new HashSet<EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING>();
        }
        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }
        public virtual BS__EMS_USER BS__EMS_USER { get; set; }
        public virtual ICollection<EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING> EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPINGS { get; set; }
    }
}
