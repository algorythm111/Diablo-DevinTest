using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.FieldLevelRestriction
{
    [Table("EMS_EQUITYHOLDER_FILTER_FIELDS")]
    public partial class EMS_EQUITYHOLDER_FILTER_FIELD
    {
        [Key]
        public long ID { get; set; }

        public string FIELDNAME { get; set; }
        public string FIELDTYPE { get; set; }
        public long FIELDSOURCEID { get; set; }
        public string ISDELETED { get; set; }
        public DateTime CREATIONDATE { get; set; }
        public long CREATEDBYUSERID { get; set; }
        public DateTime LASTMODDATETIME { get; set; }
        public long LASTMODUSERID { get; set; }
    }
}
