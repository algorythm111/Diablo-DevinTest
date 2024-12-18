using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Plans
{
    [Table("EMS_DIV_EQUIV_PAYMENT")]
    public partial class EMS_DIV_EQUIV_PAYMENT
    {
        public EMS_DIV_EQUIV_PAYMENT()
        {
            EMS_DIV_EQUIVALENTS = new HashSet<EMS_DIV_EQUIVALENTS>();
        }

        [Key]
        public decimal DIVEQUIVPAYMENTID { get; set; }

        public decimal STOCKOPTIONPLANID { get; set; }

        [Required]
        [StringLength(5)]
        public string RESTRICTEDSTOCKTYPECODE { get; set; }

        public DateTime DIVDATE { get; set; }

        [Required]
        [StringLength(1)]
        public string DIVEQUIV { get; set; }

        public decimal? FMV { get; set; }

        public DateTime? PAYMENTDATE { get; set; }

        public decimal? SHAREPAYMENTRATE { get; set; }

        public decimal? CASHPAYMENTRATE { get; set; }

        [Required]
        [StringLength(1)]
        public string DEVESTINGMETHOD { get; set; }

        [StringLength(25)]
        public string DIVEQUIVALENTIDENTIFIER { get; set; }

        public decimal? INTERESTRATE { get; set; }
        public int? FREQUENCY { get; set; }
        public int? ACCRUALDAYS { get; set; }

        [StringLength(1)]
        public string ISINPREVIEW { get; set; }

        public virtual BS__EMS_STOCK_OPTION_PLAN BS__EMS_STOCK_OPTION_PLAN { get; set; }

        public virtual ICollection<EMS_DIV_EQUIVALENTS> EMS_DIV_EQUIVALENTS { get; set; }
    }
}
