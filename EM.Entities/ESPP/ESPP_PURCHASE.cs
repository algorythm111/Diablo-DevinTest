using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.ESPP
{
    [Table("ESPP_PURCHASE")]
    public partial class ESPP_PURCHASE
    {
        public ESPP_PURCHASE()
        {
            ESPP_EMPLOYEE_TRANSACTION = new HashSet<ESPP_EMPLOYEE_TRANSACTION>();
        }

        [Key]
        public decimal PURCHASEID { get; set; }

        public decimal? ESPPPLANID { get; set; }

        public DateTime? PURCHASEDATE { get; set; }

        public decimal? PURCHASEPRICE { get; set; }

        public decimal? TOTALCASHCONTRIBUTION { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public decimal? FMVONPURCHDATE { get; set; }

        public decimal? SEQUENCENR { get; set; }

        public decimal? MASTERPURCHASEID { get; set; }

        public virtual ICollection<ESPP_EMPLOYEE_TRANSACTION> ESPP_EMPLOYEE_TRANSACTION { get; set; }

        public virtual ESPP_PLAN ESPP_PLAN { get; set; }
    }
}
