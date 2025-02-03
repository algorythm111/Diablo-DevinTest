using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.FieldLevelRestriction
{
    [Table("EMS_EQUITYHOLDER_MASK_FIELD")]
    public partial class EMS_EQUITYHOLDER_MASK_FIELD
    {

        public EMS_EQUITYHOLDER_MASK_FIELD()
        {
            this.EMS_EQUITYHOLDER_MASK_FIELD_VALUE = new HashSet<EMS_EQUITYHOLDER_MASK_FIELD_VALUE>();
        }
        [Key]
        public long FIELDID { get; set; }
        public Nullable<long> GROUPID { get; set; }
        public string DISPLAYNAME { get; set; }
        public string TABLENAME { get; set; }
        public string COLUMNNAME { get; set; }
        public string RESTRICTIONDEFINED { get; set; }

        public virtual EMS_EQUITYHOLDER_MASK_GROUP EMS_EQUITYHOLDER_MASK_GROUP { get; set; }
        public virtual ICollection<EMS_EQUITYHOLDER_MASK_FIELD_VALUE> EMS_EQUITYHOLDER_MASK_FIELD_VALUE { get; set; }
    }

}
