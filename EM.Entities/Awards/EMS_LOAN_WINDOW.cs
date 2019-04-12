using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Awards
{
    [Table("EMS_LOAN_WINDOW")]
    public partial class EMS_LOAN_WINDOW
    {
        public EMS_LOAN_WINDOW()
        {
            EMS_LOAN = new HashSet<EMS_LOAN>();
            EMS_LOAN_WINDOW_INTEREST_RATE = new HashSet<EMS_LOAN_WINDOW_INTEREST_RATE>();
        }

        [Key]
        public decimal LOANWINDOWID { get; set; }

        public decimal COMPANYID { get; set; }

        public DateTime BEGINDATE { get; set; }

        public DateTime ENDDATE { get; set; }

        [StringLength(250)]
        public string WINDOWNAME { get; set; }

        public DateTime LOANMATURITYDATE { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public DateTime? SALEEFFECTIVEDATE { get; set; }

        public virtual ICollection<EMS_LOAN> EMS_LOAN { get; set; }

        public virtual ICollection<EMS_LOAN_WINDOW_INTEREST_RATE> EMS_LOAN_WINDOW_INTEREST_RATE { get; set; }
    }
}
