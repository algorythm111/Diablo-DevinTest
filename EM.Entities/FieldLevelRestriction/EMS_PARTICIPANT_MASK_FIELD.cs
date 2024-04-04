using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.FieldLevelRestriction
{
    //[Table("EMS_PARTICIPANT_MASK_FIELD")]
    public partial class EMS_PARTICIPANT_MASK_FIELD
    {  
        public int FIELDID { get; set; }
        public int? GROUPID { get; set; }
        public string DISPLAYNAME { get; set; }
        public string TABLENAME { get; set; }
        public string COLUMNNAME { get; set; }

        public virtual EMS_PARTICIPANT_MASK_GROUP EMS_PARTICIPANT_MASK_GROUP { get; set; }
    }

}
