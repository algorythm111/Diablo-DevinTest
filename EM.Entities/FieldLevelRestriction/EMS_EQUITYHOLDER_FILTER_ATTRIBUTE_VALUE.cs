using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.FieldLevelRestriction
{
    [Table("EMS_EQUITYHOLDER_FILTER_ATTRIBUTE_VALUE")]
    public partial class EMS_EQUITYHOLDER_FILTER_ATTRIBUTE_VALUE
    {
        [Key]
        public long ID { get; set; }
        public long EQUITYHOLDERATTRIBUTEID { get; set; }
        public long FILTERID { get; set; }
        
        public string EQUITYHOLDERATTRIBUTEVALUE { get; set; }
        public DateTime CREATIONDATE { get; set; }
        public long CREATEDBYUSERID { get; set; }
        public DateTime LASTMODDATETIME { get; set; }
        public long LASTMODUSERID { get; set; }
        [ForeignKey("FILTERID")]
        public virtual EMS_EQUITYHOLDER_FILTERS EMS_EQUITYHOLDER_FILTERS { get; set; }
    }
}
