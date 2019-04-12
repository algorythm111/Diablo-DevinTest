using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Equityholders;

namespace EM.Entities.Awards
{
    [Table("EMS_AWARD_LOAN")]
    public partial class EMS_AWARD_LOAN
    {
        public EMS_AWARD_LOAN()
        {
            EMS_LOAN_PAYMENT = new HashSet<EMS_LOAN_PAYMENT>();
        }

        [Key]
        public decimal AWARDLOANID { get; set; }

        public decimal EQUITYHOLDERID { get; set; }

        public decimal RSAWARDID { get; set; }

        public DateTime? AWARDLOANDATE { get; set; }

        [StringLength(30)]
        public string LOANNUMBER { get; set; }

        [StringLength(30)]
        public string LOANGROUP { get; set; }

        [StringLength(1)]
        public string LOANSTATUS { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual ICollection<EMS_LOAN_PAYMENT> EMS_LOAN_PAYMENT { get; set; }

        public virtual EMS_EQUITYHOLDER EMS_EQUITYHOLDER { get; set; }

        public virtual EMS_RS_AWARD EMS_RS_AWARD { get; set; }
    }
}
