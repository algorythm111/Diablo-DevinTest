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
    [Table("EMS_PARTICIPANT_MASK_ENTITY")]
    public partial class EMS_PARTICIPANT_MASK_ENTITY
    {
        public EMS_PARTICIPANT_MASK_ENTITY()
        {
            EMS_PARTICIPANT_MASK_ATTRIBUTE_VALUE = new HashSet<EMS_PARTICIPANT_MASK_ATTRIBUTE_VALUE>();
            EMS_PARTICIPANT_MASK_GROUP_VALUE = new HashSet<EMS_PARTICIPANT_MASK_GROUP_VALUE>();
            EMS_PARTICIPANT_MASK_FIELD_VALUE = new HashSet<EMS_PARTICIPANT_MASK_FIELD_VALUE>();
        }
        public int MASKID { get; set; }
        public string MASKNAME { get; set; }
        public int COMPANYID { get; set; }
        public string ISDELETED { get; set; }
        public int LASTMODUSERID { get; set; }
        public DateTime LASTMODDATETIME { get; set; }

        public virtual ICollection<EMS_PARTICIPANT_MASK_ATTRIBUTE_VALUE> EMS_PARTICIPANT_MASK_ATTRIBUTE_VALUE { get; set; }
        public virtual ICollection<EMS_PARTICIPANT_MASK_GROUP_VALUE> EMS_PARTICIPANT_MASK_GROUP_VALUE { get; set; }
        public virtual ICollection<EMS_PARTICIPANT_MASK_FIELD_VALUE> EMS_PARTICIPANT_MASK_FIELD_VALUE { get; set; }
    }

}
