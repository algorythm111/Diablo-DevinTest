using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Plans;

namespace EM.Entities.Plans
{
    [Table("EMS_PROP_OPTION_GRANT_NEXT_NUM")]
    public class EMS_PROP_OPTION_GRANT_NEXT_NUM
    {
        [Key]
        [Column(Order = 0)]
        public decimal PROPOSEDPLANID { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(5)]
        public string OPTIONTYPECODE { get; set; }

        public decimal NEXTNUMBER { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual EMS_PROPOSED_PLAN EMS_PROPOSED_PLAN { get; set; }
    }
}
