using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Management
{
    [Table("EASIMGT_PRODUCT_ITEM")]
    public partial class EASIMGT_PRODUCT_ITEM
    {
        public EASIMGT_PRODUCT_ITEM()
        {
            EASIMGT_COMPANY_PRODUCT = new HashSet<EASIMGT_COMPANY_PRODUCT>();
            //EASIMGT_INVOICE_DETAIL = new HashSet<EASIMGT_INVOICE_DETAIL>();
            //EASIMGT_SALESREP_PROD_COMRATE = new HashSet<EASIMGT_SALESREP_PROD_COMRATE>();
        }

        [Key]
        public decimal PRODUCTITEMID { get; set; }

        [Required]
        [StringLength(100)]
        public string PRODUCTCODE { get; set; }

        [Required]
        [StringLength(1)]
        public string PRODUCTTYPECODE { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public decimal LASTMODUSERID { get; set; }

        public virtual ICollection<EASIMGT_COMPANY_PRODUCT> EASIMGT_COMPANY_PRODUCT { get; set; }

        //public virtual ICollection<EASIMGT_INVOICE_DETAIL> EASIMGT_INVOICE_DETAIL { get; set; }

        //public virtual ICollection<EASIMGT_SALESREP_PROD_COMRATE> EASIMGT_SALESREP_PROD_COMRATE { get; set; }
    }
}
