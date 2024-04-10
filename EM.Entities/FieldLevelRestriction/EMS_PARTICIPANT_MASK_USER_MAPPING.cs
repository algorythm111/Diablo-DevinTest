using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.FieldLevelRestriction
{
    [Table("EMS_PARTICIPANT_MASK_USER_MAPPING")]
    public partial class EMS_PARTICIPANT_MASK_USER_MAPPING
    {
        [Key]
        public decimal ID { get; set; }
        public decimal MASKID { get; set; }
        public decimal USERID { get; set; }
        public Nullable<decimal> USERROLEID { get; set; }
        public decimal LASTMODUSERID { get; set; }
        public System.DateTime LASTMODDATETIME { get; set; }

        public virtual EMS_PARTICIPANT_MASK_ENTITY EMS_PARTICIPANT_MASK_ENTITY { get; set; }
    }
}
