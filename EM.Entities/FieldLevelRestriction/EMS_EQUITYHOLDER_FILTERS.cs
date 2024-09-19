using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.FieldLevelRestriction
{
    [Table("EMS_EQUITYHOLDER_FILTERS")]
    public partial class EMS_EQUITYHOLDER_FILTERS
    {
        [Key]
        public long ID { get; set; }
        public string FILTERNAME { get; set; }
        public long COMPANYID { get; set; }
        public string ISDELETED { get; set; }
        public DateTime CREATIONDATE { get; set; }
        public long CREATEDBYUSERID { get; set; }
        public DateTime LASTMODDATETIME { get; set; }
        public long LASTMODUSERID { get; set; }
        public virtual ICollection<EMS_EQUITYHOLDER_FILTER_ATTRIBUTE_VALUE> EMS_EQUITYHOLDER_FILTER_ATTRIBUTE_VALUES { get; set; }
        public virtual ICollection<EMS_EQUITYHOLDER_FILTER_FIELD_VALUE> EMS_EQUITYHOLDER_FILTER_FIELD_VALUES { get; set; }
        public virtual ICollection<EMS_EQUITYHOLDER_FILTER_USER_MAPPING> EMS_EQUITYHOLDER_FILTER_USER_MAPPINGS { get; set; }

        public EMS_EQUITYHOLDER_FILTERS()
        {
            EMS_EQUITYHOLDER_FILTER_ATTRIBUTE_VALUES = new HashSet<EMS_EQUITYHOLDER_FILTER_ATTRIBUTE_VALUE>();
            EMS_EQUITYHOLDER_FILTER_FIELD_VALUES = new HashSet<EMS_EQUITYHOLDER_FILTER_FIELD_VALUE>();
            EMS_EQUITYHOLDER_FILTER_USER_MAPPINGS = new HashSet<EMS_EQUITYHOLDER_FILTER_USER_MAPPING>();
        }
    }
}
