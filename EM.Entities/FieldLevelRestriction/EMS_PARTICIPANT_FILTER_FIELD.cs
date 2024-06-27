using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.FieldLevelRestriction
{
    [Table("EMS_PARTICIPANT_FILTER_FIELDS")]
    public partial class EMS_PARTICIPANT_FILTER_FIELD
    {
        [Key]
        public int ID { get; set; }

        public string FIELDNAME { get; set; }
        public string FIELDTYPE { get; set; }
        public int FIELDSOURCEID { get; set; }
        public int ISDELETED { get; set; }
        public DateTime CREATIONDATE { get; set; }
        public decimal CREATEDBYUSERID { get; set; }
        public DateTime LASTMODDATETIME { get; set; }
        public decimal LASTMODUSERID { get; set; }
    }
}
