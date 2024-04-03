using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.Entities.Companies;
using EM.Entities.Users;

namespace EM.Entities.FieldLevelRestriction
{
    [Table("EMS_PARTICIPANT_MASK_GROUP_VALUE")]
    public partial class EMS_PARTICIPANT_MASK_GROUP_VALUE
    {
        public int ID { get; set; }
        public int MASKID { get; set; }
        public int GROUPID { get; set; }
        public int LASTMODUSERID { get; set; }
        public DateTime LASTMODDATETIME { get; set; }

        public virtual EMS_PARTICIPANT_MASK_ENTITY EMS_PARTICIPANT_MASK_ENTITY { get; set; }
        public virtual EMS_PARTICIPANT_MASK_GROUP EMS_PARTICIPANT_MASK_GROUP { get; set; } 
    }

}
