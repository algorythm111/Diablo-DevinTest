using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.FieldLevelRestriction
{
    [Table("EMS_MASK_GROUP_API_ROUTE_MAPPING")]
    public partial class EMS_MASK_GROUP_API_ROUTE_MAPPING
    {
        [Key]
        public long ID { get; set; }
        public long GROUPID { get; set; }
        public string APIROUTE { get; set; }

        public virtual EMS_EQUITYHOLDER_MASK_GROUP EMS_EQUITYHOLDER_MASK_GROUP { get; set; }
    }
}
