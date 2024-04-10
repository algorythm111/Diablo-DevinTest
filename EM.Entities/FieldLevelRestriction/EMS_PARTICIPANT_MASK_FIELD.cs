using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.FieldLevelRestriction
{
    [Table("EMS_PARTICIPANT_MASK_FIELD")]
    public partial class EMS_PARTICIPANT_MASK_FIELD
    {

        public EMS_PARTICIPANT_MASK_FIELD()
        {
            this.EMS_PARTICIPANT_MASK_FIELD_VALUE = new HashSet<EMS_PARTICIPANT_MASK_FIELD_VALUE>();
        }
        [Key]
        public decimal FIELDID { get; set; }
        public Nullable<decimal> GROUPID { get; set; }
        public string DISPLAYNAME { get; set; }
        public string TABLENAME { get; set; }
        public string COLUMNNAME { get; set; }

        public virtual EMS_PARTICIPANT_MASK_GROUP EMS_PARTICIPANT_MASK_GROUP { get; set; }
        public virtual ICollection<EMS_PARTICIPANT_MASK_FIELD_VALUE> EMS_PARTICIPANT_MASK_FIELD_VALUE { get; set; }
    }

}
