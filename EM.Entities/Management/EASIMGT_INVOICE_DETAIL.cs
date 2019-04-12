using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Management
{
    [Table("EASIMGT_INVOICE_DETAIL")]
    public partial class EASIMGT_INVOICE_DETAIL
    {
        [Key]
        public decimal INVOICEDETAILID { get; set; }

        public decimal INVOICEID { get; set; }

        public decimal PRODUCTITEMID { get; set; }

        public decimal PRODUCTAMOUNT { get; set; }

        public decimal BILLEDAMOUNT { get; set; }

        public decimal? PARTICIPANTTIER { get; set; }

        [StringLength(100)]
        public string NOTE { get; set; }

        public DateTime? NEXTRENEWALDATE { get; set; }

        public decimal? BILLINGCYCLEMONTHS { get; set; }

        public decimal? INITIALPRICINGTERM { get; set; }

        public decimal? INITIALANNUALINCREASECAP { get; set; }

        public decimal? SUBSEQANNUALINCREASECAP { get; set; }

        public decimal? INACTIVEPARTCOUNTALLOWANCE { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public decimal LASTMODUSERID { get; set; }

        public virtual EASIMGT_INVOICE_HEADER EASIMGT_INVOICE_HEADER { get; set; }

        public virtual EASIMGT_PRODUCT_ITEM EASIMGT_PRODUCT_ITEM { get; set; }
    }
}
