using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Awards
{
    [Table("EMS_LOAN_PAYMENT")]
    public partial class EMS_LOAN_PAYMENT
    {
        [Key]
        public decimal LOANPAYMENTID { get; set; }

        public DateTime? PAYMENTDATE { get; set; }

        [StringLength(4)]
        public string PAYMENTTYPE { get; set; }

        public decimal? AWARDLOANID { get; set; }

        public decimal? PAYMENTAMOUNT { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [StringLength(1)]
        public string APPLYTO { get; set; }

        public virtual EMS_AWARD_LOAN EMS_AWARD_LOAN { get; set; }
    }
}
