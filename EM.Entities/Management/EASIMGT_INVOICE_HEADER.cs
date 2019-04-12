using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;

namespace EM.Entities.Management
{
    [Table("EASIMGT_INVOICE_HEADER")]
    public partial class EASIMGT_INVOICE_HEADER
    {
        public EASIMGT_INVOICE_HEADER()
        {
            EASIMGT_INVOICE_DETAIL = new HashSet<EASIMGT_INVOICE_DETAIL>();
        }

        [Key]
        public decimal INVOICEID { get; set; }

        public decimal COMPANYID { get; set; }

        [Required]
        [StringLength(25)]
        public string INVOICENUMBER { get; set; }

        public DateTime INVOICEDATE { get; set; }

        [Required]
        [StringLength(15)]
        public string INVOICETYPE { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public decimal LASTMODUSERID { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual ICollection<EASIMGT_INVOICE_DETAIL> EASIMGT_INVOICE_DETAIL { get; set; }
    }
}
