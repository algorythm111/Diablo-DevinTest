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
    [Table("EMS_EQUITYHOLDER_MASK_ENTITY")]
    public partial class EMS_EQUITYHOLDER_MASK_ENTITY
    {
        public EMS_EQUITYHOLDER_MASK_ENTITY()
        {
            this.EMS_EQUITYHOLDER_MASK_ATTRIBUTE_VALUE = new HashSet<EMS_EQUITYHOLDER_MASK_ATTRIBUTE_VALUE>();
            this.EMS_EQUITYHOLDER_MASK_FIELD_VALUE = new HashSet<EMS_EQUITYHOLDER_MASK_FIELD_VALUE>();
            this.EMS_EQUITYHOLDER_MASK_GROUP_VALUE = new HashSet<EMS_EQUITYHOLDER_MASK_GROUP_VALUE>();
            this.EMS_EQUITYHOLDER_MASK_USER_MAPPING = new HashSet<EMS_EQUITYHOLDER_MASK_USER_MAPPING>();
            this.EMS_LOGIDATACUBE_MASK_FOLDER_DATA  = new HashSet<EMS_LOGIDATACUBE_MASK_FOLDER_DATA>();
        }
        [Key]
        public long MASKID { get; set; }
        public string MASKNAME { get; set; }
        public long COMPANYID { get; set; }
        public string ISDELETED { get; set; }
        public long LASTMODUSERID { get; set; }
        public System.DateTime LASTMODDATETIME { get; set; }


        public virtual ICollection<EMS_EQUITYHOLDER_MASK_ATTRIBUTE_VALUE> EMS_EQUITYHOLDER_MASK_ATTRIBUTE_VALUE { get; set; }

        public virtual ICollection<EMS_LOGIDATACUBE_MASK_FOLDER_DATA> EMS_LOGIDATACUBE_MASK_FOLDER_DATA { get; set; }

        public virtual ICollection<EMS_EQUITYHOLDER_MASK_FIELD_VALUE> EMS_EQUITYHOLDER_MASK_FIELD_VALUE { get; set; }

        public virtual ICollection<EMS_EQUITYHOLDER_MASK_GROUP_VALUE> EMS_EQUITYHOLDER_MASK_GROUP_VALUE { get; set; }

        public virtual ICollection<EMS_EQUITYHOLDER_MASK_USER_MAPPING> EMS_EQUITYHOLDER_MASK_USER_MAPPING { get; set; }
    }

}
