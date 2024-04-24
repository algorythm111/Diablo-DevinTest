using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.FieldLevelRestriction
{
    [Table("EMS_PARTICIPANT_FILTER_USER_MAPPING")]
    public partial class EMS_PARTICIPANT_FILTER_USER_MAPPING
    {
        [Key]
        public decimal ID { get; set; }
        public decimal FILTERID { get; set; }
        public decimal USERID { get; set; }
        public Nullable<decimal> USERROLEID { get; set; }
        public DateTime CREATIONDATE { get; set; }
        public decimal CREATEDBYUSERID { get; set; }
        public DateTime LASTMODDATETIME { get; set; }
        public decimal LASTMODUSERID { get; set; }
    }
}
