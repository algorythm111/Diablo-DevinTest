using EM.Entities.Awards;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Plans
{
    [Table("EMS_PROP_PLAN_RESERVE_FACTOR")]
    public class EMS_PROP_PLAN_RESERVE_FACTOR
    {
        [Key]
        public decimal PLANRESERVEFACTORID { get; set; }

        public decimal? EMSAWARDTYPEID { get; set; }

        public decimal? PROPOSEDPLANID { get; set; }

        public DateTime ASOFDATE { get; set; }

        public decimal RESERVEFACTOR { get; set; }

        [Required]
        [StringLength(1)]
        public string ROUNDINGCHOICE { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public decimal LASTMODUSERID { get; set; }

        [Required]
        [StringLength(1)]
        public string APPLYMAXPERFORMANCEFACTOR { get; set; }

        [Required]
        [StringLength(1)]
        public string RETURNPERFCANCELLEDSHARES { get; set; }

        [Required]
        [StringLength(1)]
        public string RETURNSHARESONMEASUREMENTDATE { get; set; }
        
        [Required]
        [StringLength(1)] 
        public string DONOTDRAWSHARESFROMRESERVEPOOL { get; set; }

        public virtual EMS_PROPOSED_PLAN EMS_PROPOSED_PLAN { get; set; }

        public virtual EMS_AWARD_TYPE EMS_AWARD_TYPE { get; set; }
    }
}
