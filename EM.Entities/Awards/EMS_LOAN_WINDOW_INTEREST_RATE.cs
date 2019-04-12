using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Awards
{
    [Table("EMS_LOAN_WINDOW_INTEREST_RATE")]
    public partial class EMS_LOAN_WINDOW_INTEREST_RATE
    {
        [Key]
        [Column(Order = 0)]
        public decimal LOANWINDOWID { get; set; }

        [Key]
        [Column(Order = 1)]
        public decimal MINNAVLOANRATIO { get; set; }

        public decimal INTERESTRATE { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual EMS_LOAN_WINDOW EMS_LOAN_WINDOW { get; set; }
    }
}
