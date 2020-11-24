using EM.Entities.Plans;
using EM.Entities.Securities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Analytics
{
    [Table("EMS_OUTCOME_SCENARIO_LINK")]
    public partial class EMS_OUTCOME_SCENARIO_LINK
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        [Required]
        public decimal SCENARIOID { get; set; }

        public decimal? PROPOSEDSECURITYID { get; set; }
        
        public decimal? PROPOSEDPLANID { get; set; }
        
        public decimal? PROPOSEDSEEDCAPITALID { get; set; }

        public virtual EMS_OUTCOME_SCENARIO EMS_OUTCOME_SCENARIO { get; set; }

        public virtual EMS_PROPOSED_SECURITIES EMS_PROPOSED_SECURITIES { get; set; }

        //public virtual EMS_PROPOSED_PLAN EMS_PROPOSED_PLAN { get; set; }

        public virtual EMS_PROPOSED_SEEDCAPITAL EMS_PROPOSED_SEEDCAPITAL { get; set; }
    }
}
