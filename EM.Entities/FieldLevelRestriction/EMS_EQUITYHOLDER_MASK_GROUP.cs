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
    [Table("EMS_EQUITYHOLDER_MASK_GROUP")]
    public partial class EMS_EQUITYHOLDER_MASK_GROUP
    {
         public EMS_EQUITYHOLDER_MASK_GROUP()
        {
            this.EMS_EQUITYHOLDER_MASK_FIELD = new HashSet<EMS_EQUITYHOLDER_MASK_FIELD>();
            this.EMS_EQUITYHOLDER_MASK_GROUP1 = new HashSet<EMS_EQUITYHOLDER_MASK_GROUP>();
            this.EMS_EQUITYHOLDER_MASK_GROUP_VALUE = new HashSet<EMS_EQUITYHOLDER_MASK_GROUP_VALUE>();
            this.EMS_MASK_GROUP_API_ROUTE_MAPPING = new HashSet<EMS_MASK_GROUP_API_ROUTE_MAPPING>();
        }
        [Key]
        public long GROUPID { get; set; }
        public string NAME { get; set; }
        public long GROUPLEVEL { get; set; }
        public Nullable<long> PARENTGROUPID { get; set; }
        public string SHOWINDIVIDUALFIELDS { get; set; }
        public string RESTRICTIONDEFINED { get; set; }

        public virtual ICollection<EMS_EQUITYHOLDER_MASK_FIELD> EMS_EQUITYHOLDER_MASK_FIELD { get; set; }
        public virtual ICollection<EMS_EQUITYHOLDER_MASK_GROUP> EMS_EQUITYHOLDER_MASK_GROUP1 { get; set; }
        public virtual EMS_EQUITYHOLDER_MASK_GROUP EMS_EQUITYHOLDER_MASK_GROUP2 { get; set; }
        public virtual ICollection<EMS_EQUITYHOLDER_MASK_GROUP_VALUE> EMS_EQUITYHOLDER_MASK_GROUP_VALUE { get; set; }
        public virtual ICollection<EMS_MASK_GROUP_API_ROUTE_MAPPING> EMS_MASK_GROUP_API_ROUTE_MAPPING { get; set; }
    }
}
