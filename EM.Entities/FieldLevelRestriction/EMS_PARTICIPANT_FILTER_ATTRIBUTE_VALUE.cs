using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.FieldLevelRestriction
{
    [Table("EMS_PARTICIPANT_FILTER_ATTRIBUTE_VALUE")]
    public partial class EMS_PARTICIPANT_FILTER_ATTRIBUTE_VALUE
    {
        [Key]
        public decimal ID { get; set; }
        public decimal PARTICIPANTATTRIBUTEID { get; set; }
        public decimal FILTERID { get; set; }
        
        public string PARTICIPANYATTRIBUTEVALUE { get; set; }
        public DateTime CREATIONDATE { get; set; }
        public decimal CREATEDBYUSERID { get; set; }
        public DateTime LASTMODDATETIME { get; set; }
        public decimal LASTMODUSERID { get; set; }
        [ForeignKey("FILTERID")]
        public virtual EMS_PARTICIPANT_FILTERS EMS_PARTICIPANT_FILTERS { get; set; }
    }
}
