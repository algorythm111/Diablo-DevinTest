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
        
        //public decimal? PROPOSEDPLANID { get; set; }

        public virtual EMS_OUTCOME_SCENARIO EMS_OUTCOME_SCENARIO { get; set; }

        // TODO !!! change to proposed !!!
        public virtual BS__EMS_SECURITIES BS__EMS_SECURITIES { get; set; }

        // TODO !!! change to proposed !!!
        //public virtual BS__EMS_STOCK_OPTION_PLAN BS__EMS_STOCK_OPTION_PLAN { get; set; }
    }
}
