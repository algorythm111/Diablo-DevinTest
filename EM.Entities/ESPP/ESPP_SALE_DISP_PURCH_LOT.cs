using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.ESPP
{
    [Table("ESPP_SALE_DISP_PURCH_LOT")]
    public partial class ESPP_SALE_DISP_PURCH_LOT
    {
        [Key]
        public decimal? PURCHASELOTID { get; set; }

        public decimal? DISPOSITIONID { get; set; }

        public decimal? EMPLOYEETRANSACTIONID { get; set; }

        public decimal? NRSHARES { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [StringLength(2)]
        public string QD_DDFLAG { get; set; }

        public decimal? TAXPRICE { get; set; }

        public decimal? ORDINARYINCOME { get; set; }

        public decimal? CAPITALGAINS { get; set; }

        public virtual ESPP_DISPOSITIONS ESPP_DISPOSITIONS { get; set; }

        public virtual ESPP_EMPLOYEE_TRANSACTION ESPP_EMPLOYEE_TRANSACTION { get; set; }

        public ESPP_SALE_DISP_PURCH_LOT() { }
    }
}
