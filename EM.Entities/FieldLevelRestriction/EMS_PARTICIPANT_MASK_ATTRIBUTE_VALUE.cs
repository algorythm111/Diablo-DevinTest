using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.Entities.Users;
using EM.Entities.ParticipantAttribute;

namespace EM.Entities.FieldLevelRestriction
{
    [Table("EMS_PARTICIPANT_MASK_ATTRIBUTE_VALUE")]
    public partial class EMS_PARTICIPANT_MASK_ATTRIBUTE_VALUE
    {
        public int ID { get; set; }
        public int MASKID { get; set; }
        public int PARTICIPANTATTRIBUTEID { get; set; }
        public int LASTMODUSERID { get; set; }
        public DateTime LASTMODDATETIME { get; set; }

        public virtual EMS_PARTICIPANT_MASK_ENTITY EMS_PARTICIPANT_MASK_ENTITY { get; set; }
        public virtual EMS_PARTICIPANT_ATTRIBUTE EMS_PARTICIPANT_ATTRIBUTE { get; set; }
    }
}
