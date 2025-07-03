using EM.Entities.Plans;
using EM.Entities.Users;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Companies
{
    [Table("EMS_PLAN_RETIREMENT_ELIGIBLE_SETTINGS")]
    public class EMS_PLAN_RETIREMENT_ELIGIBLE_SETTINGS
    {
        [Key]
        public decimal ID { get; set; }

        public decimal PLANID { get; set; }

        [StringLength(1)]
        public string ELIGIBLESHARESSETTING { get; set; }

        [StringLength(1)]
        public string PRORATIONTYPE { get; set; }

        public decimal? CONSTANTRATIOOF { get; set; }

        [StringLength(1)]
        public string NUMERATORROUNDING { get; set; }

        [StringLength(1)]
        public string NUMERATORSTARTDATE { get; set; }

        [StringLength(1)]
        public string NUMERATORSTARTDATETYPE { get; set; }

        [StringLength(1)]
        public string NUMERATORENDDATE { get; set; }

        [StringLength(1)]
        public string DENOMINATORROUNDING { get; set; }

        [StringLength(1)]
        public string DENOMINATORSTARTDATE { get; set; }

        [StringLength(1)]
        public string DENOMINATORSTARTDATETYPE { get; set; }

        [StringLength(1)]
        public string DENOMINATORENDDATE { get; set; }

        [StringLength(1)]
        public string DENOMINATORENDDATETYPE { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public decimal LASTMODUSERID { get; set; }

        public int? MONTHSCONSTANT { get; set; }

        [Required]
        [StringLength(1)]
        public string INCLUDEENDDATEINPRORATION { get; set; }
        public BS__EMS_STOCK_OPTION_PLAN BS__EMS_STOCK_OPTION_PLAN { get; set; }
        public BS__EMS_USER BS__EMS_USER { get; set; }
    }
}
