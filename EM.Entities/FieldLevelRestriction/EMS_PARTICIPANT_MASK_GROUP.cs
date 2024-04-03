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
            EMS_PARTICIPANT_MASK_FIELD = new HashSet<EMS_PARTICIPANT_MASK_FIELD>();
        }
        public int GROUPID { get; set; }
        public string NAME { get; set; }
        public int GROUPLEVEL { get; set; }
        public int? PARENTGROUPID { get; set; }
        public string SHOWINDIVIDUALFIELDS { get; set; }
        public virtual ICollection<EMS_PARTICIPANT_MASK_FIELD> EMS_PARTICIPANT_MASK_FIELD { get; set; }
        

    }
}
