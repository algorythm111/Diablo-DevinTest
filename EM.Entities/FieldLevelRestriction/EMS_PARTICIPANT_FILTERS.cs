using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.FieldLevelRestriction
{
    [Table("EMS_PARTICIPANT_FILTERS")]
    public partial class EMS_PARTICIPANT_FILTERS
    {
        [Key]
        public decimal ID { get; set; }
        public string FILTERNAME { get; set; }
        public decimal COMPANYID { get; set; }
        public string ISDELETED { get; set; }
        public DateTime CREATIONDATE { get; set; }
        public decimal CREATEDBYUSERID { get; set; }
        public DateTime LASTMODDATETIME { get; set; }
        public decimal LASTMODUSERID { get; set; }
        public virtual ICollection<EMS_PARTICIPANT_FILTER_ATTRIBUTE_VALUE> EMS_PARTICIPANT_FILTER_ATTRIBUTE_VALUES { get; set; }
        public virtual ICollection<EMS_PARTICIPANT_FILTER_FIELD_VALUE> EMS_PARTICIPANT_FILTER_FIELD_VALUES { get; set; }
        public virtual EMS_PARTICIPANT_FILTER_USER_MAPPING EMS_PARTICIPANT_FILTER_USER_MAPPING { get; set; }
        public EMS_PARTICIPANT_FILTERS()
        {
            EMS_PARTICIPANT_FILTER_ATTRIBUTE_VALUES = new HashSet<EMS_PARTICIPANT_FILTER_ATTRIBUTE_VALUE>();
            EMS_PARTICIPANT_FILTER_FIELD_VALUES = new HashSet<EMS_PARTICIPANT_FILTER_FIELD_VALUE>();
        }
    }
}
