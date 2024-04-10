using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.Entities.Awards;
using System.Collections;

namespace EM.Entities.FieldLevelRestriction
{
    [Table("EMS_PARTICIPANT_MASK_GROUP")]
    public partial class EMS_PARTICIPANT_MASK_GROUP
    {
         public EMS_PARTICIPANT_MASK_GROUP()
        {
            this.EMS_PARTICIPANT_MASK_FIELD = new HashSet<EMS_PARTICIPANT_MASK_FIELD>();
            this.EMS_PARTICIPANT_MASK_GROUP1 = new HashSet<EMS_PARTICIPANT_MASK_GROUP>();
            this.EMS_PARTICIPANT_MASK_GROUP_VALUE = new HashSet<EMS_PARTICIPANT_MASK_GROUP_VALUE>();
        }
        [Key]
        public decimal GROUPID { get; set; }
        public string NAME { get; set; }
        public decimal GROUPLEVEL { get; set; }
        public Nullable<decimal> PARENTGROUPID { get; set; }
        public string SHOWINDIVIDUALFIELDS { get; set; }

        public virtual ICollection<EMS_PARTICIPANT_MASK_FIELD> EMS_PARTICIPANT_MASK_FIELD { get; set; }
        public virtual ICollection<EMS_PARTICIPANT_MASK_GROUP> EMS_PARTICIPANT_MASK_GROUP1 { get; set; }
        public virtual EMS_PARTICIPANT_MASK_GROUP EMS_PARTICIPANT_MASK_GROUP2 { get; set; }
        public virtual ICollection<EMS_PARTICIPANT_MASK_GROUP_VALUE> EMS_PARTICIPANT_MASK_GROUP_VALUE { get; set; }
    }
}
