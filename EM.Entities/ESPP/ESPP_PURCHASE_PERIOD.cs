using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.ESPP
{
    [Table("ESPP_PURCHASE_PERIOD")]
    public partial class ESPP_PURCHASE_PERIOD
    {
        public ESPP_PURCHASE_PERIOD()
        {
            ESPP_EMPLOYEE_TRANSACTION = new HashSet<ESPP_EMPLOYEE_TRANSACTION>();
            ESPP_ENROLLMENT_PERIOD = new HashSet<ESPP_ENROLLMENT_PERIOD>();
        }

        [Key]
        public decimal PURCHASEPERIODID { get; set; }

        public decimal? OFFERINGPERIODID { get; set; }

        public decimal? PURCHASEPERIODNUM { get; set; }

        public DateTime? PERIODBEGINDATE { get; set; }

        public DateTime? PERIODENDDATE { get; set; }

        public decimal? PURCHASESHARELIMIT { get; set; }

        public decimal? COMPANYSHARELIMIT { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public decimal? FAIRMARKETVALUEATGRANTDATE { get; set; }

        public DateTime? SETTLEMENTDATE { get; set; }
        public DateTime? AVAILABLESALEDATE { get; set; }

        public DateTime? PURCHASEDATE { get; set; }

        public DateTime? PPGRANTDATE { get; set; }
        public DateTime? AVAILABLESALEDATE { get; set; }

        public decimal? FMVONBEGINDATE { get; set; }

        public decimal? FVO { get; set; }

        public virtual ICollection<ESPP_EMPLOYEE_TRANSACTION> ESPP_EMPLOYEE_TRANSACTION { get; set; }

        public virtual ICollection<ESPP_ENROLLMENT_PERIOD> ESPP_ENROLLMENT_PERIOD { get; set; }

        public virtual ESPP_OFFERING_PERIOD ESPP_OFFERING_PERIOD { get; set; }
        public DateTime? RESETDATE { get; set; }
    }
}
