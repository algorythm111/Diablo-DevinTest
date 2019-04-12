using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Equityholders;
using EM.Entities.Exercises;

namespace EM.Entities.Awards
{
    [Table("EMS_LOAN")]
    public partial class EMS_LOAN
    {
        public EMS_LOAN()
        {
            EMS_LOAN_EXERCISE = new HashSet<EMS_LOAN_EXERCISE>();
        }

        [Key]
        public decimal LOANID { get; set; }

        public decimal LOANWINDOWID { get; set; }

        public decimal EQUITYHOLDERID { get; set; }

        public decimal LOANNUMBER { get; set; }

        public DateTime ORIGINATIONDATE { get; set; }

        public decimal LOANAMOUNT { get; set; }

        public decimal OPTIONSAMOUNT { get; set; }

        public decimal TAXESAMOUNT { get; set; }

        public decimal INTERESTRATE { get; set; }

        public DateTime MATURITYDATE { get; set; }

        [Required]
        [StringLength(1)]
        public string STATUS { get; set; }

        public DateTime? SETTLEMENTDATE { get; set; }

        public decimal? INTERESTPAID { get; set; }

        public decimal? TOTALPAID { get; set; }

        public decimal? INTERESTTOMATURITY { get; set; }

        public decimal? AMOUNTDUEATMATURITY { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual EMS_EQUITYHOLDER EMS_EQUITYHOLDER { get; set; }

        public virtual EMS_LOAN_WINDOW EMS_LOAN_WINDOW { get; set; }

        public virtual ICollection<EMS_LOAN_EXERCISE> EMS_LOAN_EXERCISE { get; set; }
    }
}
