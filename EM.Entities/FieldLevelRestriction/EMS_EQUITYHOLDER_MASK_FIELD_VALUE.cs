using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.Entities.Users;

namespace EM.Entities.FieldLevelRestriction
{
    [Table("EMS_EQUITYHOLDER_MASK_FIELD_VALUE")]
    public partial class EMS_EQUITYHOLDER_MASK_FIELD_VALUE
    {
        [Key]
        public long ID { get; set; }
        public long MASKID { get; set; }
        public long FIELDID { get; set; }
        public string RESTRICTIONVALUE { get; set; }
        public long LASTMODUSERID { get; set; }
        public System.DateTime LASTMODDATETIME { get; set; }

        public virtual EMS_EQUITYHOLDER_MASK_ENTITY EMS_EQUITYHOLDER_MASK_ENTITY { get; set; }
        public virtual EMS_EQUITYHOLDER_MASK_FIELD EMS_EQUITYHOLDER_MASK_FIELD { get; set; }
    }
}
