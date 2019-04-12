using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Plans
{
    [Table("BS__EMS_STK_OPT_PLAN_PROVISION")]
    public partial class BS__EMS_STK_OPT_PLAN_PROVISION
    {
        [Key]
        [Column(Order = 0)]
        public decimal STOCKOPTIONPLANID { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(5)]
        public string OPTIONTYPECODE { get; set; }

        public decimal? TERMCAUSEEXPDAYS { get; set; }

        public decimal? TERMVOLUNTARYEXPDAYS { get; set; }

        public decimal? TERMINVOLUNTARYEXPDAYS { get; set; }

        public decimal? TERMDEATHEXPDAYS { get; set; }

        public decimal? TERMDISABILITYEXPDAYS { get; set; }

        public decimal? TERMRETIREMENTEXPDAYS { get; set; }

        public decimal? ELIGIBILITYDAYS { get; set; }

        public decimal EXPIRATIONYEARS { get; set; }

        public decimal? SALARYPERCENTAGE { get; set; }

        public decimal? TERM { get; set; }

        public decimal? PRICINGTERMLOOKUPID { get; set; }

        public decimal? PRICINGTERM { get; set; }

        [StringLength(1)]
        public string REQUIREEXERCISEAPPROVAL { get; set; }

        [StringLength(1)]
        public string ALLOWEARLYEXERCISE { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODROLEID { get; set; }

        public decimal? LASTMODCOMPANYFIRMID { get; set; }

        public decimal? LASTMODEMPSALESREPID { get; set; }

        [StringLength(5)]
        public string GRANTNBRPREFIX { get; set; }

        [StringLength(5)]
        public string GRANTNBRSUFFIX { get; set; }

        public decimal? TERMCAUSEEXPMOS { get; set; }

        public decimal? TERMVOLUNTARYEXPMOS { get; set; }

        public decimal? TERMINVOLUNTARYEXPMOS { get; set; }

        public decimal? TERMDEATHEXPMOS { get; set; }

        public decimal? TERMDISABILITYEXPMOS { get; set; }

        public decimal? TERMRETIREMENTEXPMOS { get; set; }

        [StringLength(1)]
        public string DEFERTOGRANTEXP { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public decimal EXPIRATIONMONTHS { get; set; }

        public decimal EXPIRATIONDAYS { get; set; }

        public virtual BS__EMS_STOCK_OPTION_PLAN BS__EMS_STOCK_OPTION_PLAN { get; set; }
    }
}
