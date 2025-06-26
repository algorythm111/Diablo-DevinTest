using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.FieldLevelRestriction
{
    [Table("EMS_EQUITYHOLDER_MASK_USER_MAPPING")]
    public partial class EMS_EQUITYHOLDER_MASK_USER_MAPPING
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ID { get; set; }
        public long MASKID { get; set; }
        public long USERID { get; set; }
        public Nullable<long> USERROLEID { get; set; }
        public long LASTMODUSERID { get; set; }
        public System.DateTime LASTMODDATETIME { get; set; }

        public virtual EMS_EQUITYHOLDER_MASK_ENTITY EMS_EQUITYHOLDER_MASK_ENTITY { get; set; }
        public EMS_EQUITYHOLDER_MASK_USER_MAPPING()
        {
            EMS_EQUITYHOLDER_MASK_ENTITY = new EMS_EQUITYHOLDER_MASK_ENTITY();
        }
    }
}
