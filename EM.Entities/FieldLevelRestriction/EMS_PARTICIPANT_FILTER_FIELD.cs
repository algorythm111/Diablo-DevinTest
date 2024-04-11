using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.FieldLevelRestriction
{
    [Table("EMS_PARTICIPANT_FILTER_FIELD")]
    public partial class EMS_PARTICIPANT_FILTER_FIELD
    {
        [Key]
        public int ID { get; set; }

        public string FIELDNAME { get; set; }
        public string FIELDTYPE { get; set; }
        public int FIELDTSOURCEID { get; set; }
        public int ISDELETED { get; set; }
        public string COLUMNNAME { get; set; }
        public int CREATEDBYUSERID { get; set; }
        public int LASTMODUSERID { get; set; }
    }
}
